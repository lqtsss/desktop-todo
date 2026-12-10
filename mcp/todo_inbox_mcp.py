#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
todo-inbox-mcp —— 给「待办 · 日程」(lqiketodo) 套的 MCP 壳

不碰挂件本体：把 MCP 调用翻译成「往 data/inbox.json 写一个数组」，再读 inbox.result.json 回执。
零第三方依赖，只用 Python 标准库，有 python 就能跑。

用法（放进任意 MCP 客户端配置）:
{
  "mcpServers": {
    "todo-inbox": {
      "command": "python",
      "args": ["todo_inbox_mcp.py", "--data-dir", "D:\\\\项目\\\\待办日程\\\\运行版（自用）\\\\data"]
    }
  }
}

支持的 op 与 inbox.schema.json 完全一致：add / done / update / del
"""

import argparse
import json
import os
import sys
import time

SERVER_NAME = "todo-inbox"
SERVER_VERSION = "1.0.0"
PROTOCOL_VERSION = "2024-11-05"

OPS_SCHEMA = {
    "type": "object",
    "properties": {
        "ops": {
            "type": "array",
            "description": "要执行的操作数组，每项含 op 字段（add/done/update/del）",
            "items": {
                "type": "object",
                "required": ["op"],
                "properties": {
                    "op": {"type": "string", "enum": ["add", "done", "update", "del"]},
                    "id": {"type": "string", "description": "任务 id（与 match 二选一）"},
                    "match": {"type": "string", "description": "按标题模糊匹配"},
                    "title": {"type": "string", "description": "add 必填；update 时为改名"},
                    "kind": {"type": "string", "enum": ["todo", "event"]},
                    "due": {"type": "string", "description": "截止时间，如 2026-12-16 12:00"},
                    "start": {"type": "string", "description": "日程开始时间"},
                    "subs": {"type": "array", "items": {"type": "string"}},
                    "note": {"type": "string"},
                    "done": {"type": "boolean", "description": "done 操作：false 表示取消完成"},
                },
            },
        },
        "wait_seconds": {
            "type": "number",
            "description": "最多等挂件执行多久（秒），默认 3",
        },
    },
    "required": ["ops"],
}

TOOLS = [
    {
        "name": "submit_ops",
        "description": (
            "把待办操作提交给桌面挂件「待办 · 日程」执行。"
            "支持 add（新建任务/日程）、done（勾选完成）、update（改标题/时间/子项）、del（进回收站）。"
            "match 按标题模糊匹配，不必记 id。返回每条操作的成功与失败明细。"
        ),
        "inputSchema": OPS_SCHEMA,
    }
]


def log(msg):
    print("[todo-inbox-mcp] " + str(msg), file=sys.stderr, flush=True)


class InboxClient:
    def __init__(self, data_dir):
        self.data_dir = os.path.abspath(data_dir)
        self.inbox = os.path.join(self.data_dir, "inbox.json")
        self.result = os.path.join(self.data_dir, "inbox.result.json")

    def submit(self, ops, wait_seconds=3.0):
        os.makedirs(self.data_dir, exist_ok=True)

        # 记录执行前的回执内容，用来判断「这是本次的新回执」而不是上一批的
        prev_text = None
        try:
            with open(self.result, encoding="utf-8") as f:
                prev_text = f.read()
        except Exception:
            prev_text = None

        # 1) 原子写入：先写 tmp 再 replace，避免挂件读到半截
        tmp = self.inbox + ".mcp.tmp"
        with open(tmp, "w", encoding="utf-8") as f:
            json.dump(ops, f, ensure_ascii=False, indent=1)
            f.flush()
            os.fsync(f.fileno())
        os.replace(tmp, self.inbox)

        started = time.time()

        # 2) 轮询回执：内容必须与执行前不同，才算本批的回执
        deadline = started + max(0.5, float(wait_seconds))
        while time.time() < deadline:
            time.sleep(0.15)
            try:
                with open(self.result, encoding="utf-8") as f:
                    text = f.read()
                data = json.loads(text)
            except Exception:
                continue
            if prev_text is not None and text == prev_text:
                continue          # 还是上一批的回执，继续等
            ts = data.get("time", "")
            try:
                t = time.mktime(time.strptime(ts, "%Y-%m-%d %H:%M:%S"))
            except Exception:
                t = 0
            if t >= started - 2:
                return {"executed": True, "result": data}

        return {"executed": False, "result": None}


def text_result(text, is_error=False):
    return {"content": [{"type": "text", "text": text}], "isError": bool(is_error)}


def handle_submit(client, args):
    ops = args.get("ops")
    if not isinstance(ops, list) or not ops:
        return text_result("参数错误：ops 必须是非空数组", True)

    bad = [o for o in ops if not isinstance(o, dict) or o.get("op") not in ("add", "done", "update", "del")]
    if bad:
        return text_result("参数错误：每项必须有 op 且为 add/done/update/del；问题项 %s"
                           % json.dumps(bad[:3], ensure_ascii=False), True)

    wait = args.get("wait_seconds", 3)
    try:
        wait = float(wait)
    except Exception:
        wait = 3.0

    out = client.submit(ops, wait)
    if not out["executed"]:
        return text_result(
            "已投递到 data/inbox.json，但 %.1f 秒内没收到回执。\n"
            "多半是挂件没在运行——下次启动它会自动执行这批操作。" % wait,
            False,
        )

    res = out["result"]
    lines = ["执行完成：成功 %s 条，失败 %s 条" % (res.get("ok", 0), res.get("fail", 0))]
    for item in res.get("results", []):
        if item.get("ok"):
            lines.append("  ✓ %s %s%s" % (item.get("op"), item.get("title") or "",
                                          ("  id=" + item["id"]) if item.get("id") else ""))
        else:
            lines.append("  ✗ %s 失败：%s" % (item.get("op"), item.get("error")))
    return text_result("\n".join(lines), res.get("fail", 0) > 0)


def make_response(req_id, result=None, error=None):
    msg = {"jsonrpc": "2.0", "id": req_id}
    if error is not None:
        msg["error"] = error
    else:
        msg["result"] = result
    return msg


def main():
    # MCP 协议规定 stdio 使用 UTF-8；Windows 默认是 GBK，必须显式指定，
    # 否则中文任务标题会被解码成乱码（含孤立代理字符，写文件时直接报错）
    try:
        sys.stdin.reconfigure(encoding="utf-8", errors="replace")
        sys.stdout.reconfigure(encoding="utf-8")
    except Exception:
        pass

    ap = argparse.ArgumentParser(description="todo-inbox MCP shell")
    ap.add_argument("--data-dir", required=True, help="挂件的 data 目录")
    args = ap.parse_args()

    client = InboxClient(args.data_dir)
    log("data dir = %s" % client.data_dir)

    for line in sys.stdin:
        line = line.strip()
        if not line:
            continue
        try:
            req = json.loads(line)
        except Exception as e:
            log("bad json: %s" % e)
            continue

        method = req.get("method")
        req_id = req.get("id")
        params = req.get("params") or {}

        # 通知（没有 id）不需要回复
        if req_id is None:
            if method == "notifications/initialized":
                log("initialized")
            continue

        if method == "initialize":
            resp = make_response(req_id, {
                "protocolVersion": PROTOCOL_VERSION,
                "capabilities": {"tools": {}},
                "serverInfo": {"name": SERVER_NAME, "version": SERVER_VERSION},
            })
        elif method == "tools/list":
            resp = make_response(req_id, {"tools": TOOLS})
        elif method == "tools/call":
            name = params.get("name")
            if name != "submit_ops":
                resp = make_response(req_id, error={"code": -32602, "message": "未知工具：%s" % name})
            else:
                try:
                    resp = make_response(req_id, handle_submit(client, params.get("arguments") or {}))
                except Exception as e:
                    resp = make_response(req_id, text_result("执行异常：%s" % e, True))
        elif method == "ping":
            resp = make_response(req_id, {})
        else:
            resp = make_response(req_id, error={"code": -32601, "message": "未实现：%s" % method})

        sys.stdout.write(json.dumps(resp, ensure_ascii=False) + "\n")
        sys.stdout.flush()


if __name__ == "__main__":
    main()
# todo-inbox-mcp —— 给「待办 · 日程」套的 MCP 壳

> **AI 优先用这个，而不是直接写 inbox.json**：这里会校验参数、返回结构化回执（成功/失败 + 任务 id），
> 出错能立刻发现；底层仍然只是往 `inbox.json` 写数组，挂件本体零改动。

单文件，**零第三方依赖**（只用 Python 标准库），把 MCP 调用翻译成「往 `data/inbox.json` 写一个数组」，
再读 `inbox.result.json` 回执。**挂件本体零改动**——协议改版只换这层壳。

## 为什么是壳，不是内嵌

| | 壳（本方案） | 内嵌 MCP/HTTP 服务 |
|---|---|---|
| 挂件体积 | 0.25 MB 不变 | 要引依赖，体积和启动都变重 |
| 攻击面 | 无端口、无 token | 要管端口、鉴权、生命周期 |
| 兼容面 | 任何客户端都能挂，也能绕过壳直接写文件 | 只服务支持 MCP 的客户端 |
| 契约 | `inbox.json`，人肉记事本也能写 | 专用协议 |

## 安装

需要 Python 3.8+（Windows 上装个 python 即可，无需 pip install）。

把 `todo_inbox_mcp.py` 放到任意位置，记下**挂件的 data 目录**（例如 `D:\项目\待办日程\运行版（自用）\data`）。

## 配置示例

### Claude Desktop（`claude_desktop_config.json`）
```json
{
  "mcpServers": {
    "todo-inbox": {
      "command": "python",
      "args": ["D:\\mcp\\todo_inbox_mcp.py", "--data-dir", "D:\\项目\\待办日程\\运行版（自用）\\data"]
    }
  }
}
```

### 通用（stdio 传输）
```json
{
  "mcpServers": {
    "todo-inbox": {
      "command": "python",
      "args": ["todo_inbox_mcp.py", "--data-dir", "<挂件的 data 目录>"]
    }
  }
}
```

## 对外只暴露一个工具

**`submit_ops`** —— 入参就是 ops 数组，字段与 `data/inbox.schema.json` 完全一致：

```json
{
  "ops": [
    { "op": "add", "title": "线性代数作业", "due": "2026-12-16 12:00",
      "subs": ["写 1-5 题", "拍照", "交到学习通"] },
    { "op": "done", "match": "城市地理学第三次作业" },
    { "op": "update", "match": "四级听力", "due": "2026-12-12 08:30" },
    { "op": "del", "match": "无人机" }
  ],
  "wait_seconds": 3
}
```

返回示例：

```
执行完成：成功 2 条，失败 0 条
  ✓ add 线性代数作业  id=t_20261211_010334_c7d7
  ✓ done 城市地理学第三次作业  id=t_20261210_201144_ab12
```

`match` 按标题**模糊匹配**（先精确后包含），AI 不必记 id。

## 行为说明

- **原子投递**：先写 `inbox.json.mcp.tmp` 再 `os.replace`，挂件不会读到半截文件
- **回执去重**：比对执行前后的 `inbox.result.json` 内容，绝不把上一批回执当成本次结果
- **挂件没开**：等待超时后如实返回「已投递，挂件未运行」；挂件**下次启动会自动执行**存量请求（v1.0.2 起支持）
- **UTF-8 强制**：MCP 协议规定 stdio 用 UTF-8，Windows 默认 GBK 会把中文标题弄乱，故显式 reconfigure
- **无状态**：无数据库、无常驻服务、无配置文件，一段 JSON 就接上了

## 已知边界

- 没有实时推送（轮询回执，最多等 `wait_seconds`）
- 本机任何进程都能写 `inbox.json`（纯本地场景可接受，安全边界就是文件权限）
- 需要挂件在运行；没运行时靠「下次启动补执行」
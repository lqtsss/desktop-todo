# 待办 · 日程（桌面待办/日程挂件）

一个 **0.25 MB** 的 Windows 桌面待办 / 日程小挂件 —— 纯本地、不联网、不要账号，数据就是一个 JSON 文件。

> C# / WPF / .NET 8 · 单进程 · 内存约 150 MB · 支持多屏边缘吸附与自动收起

---

## 特点

- **极小**：程序本体 0.25 MB（5 个文件），不含任何第三方库
- **纯本地**：不联网、不登录、不收集任何数据，数据全在你自己的电脑上
- **一个 JSON 就是全部数据**：`data\todos.json`，拷走就等于备份
- **日历 + 待办 + 日程**：月历三色点（待办 / 日程 / 逾期），左侧待办、右侧日程
- **子项进度**：任务可拆子项，勾选自动算 `2/3`
- **回收站**：删除只进回收站，可恢复 / 彻底删除
- **挂件行为**：无边框、可拖、透明度可调、置顶、**贴边自动吸附**、收成侧边细条
- **自定义外观**：背景纯色 / 背景图片 + 暗度
- **给 AI 用**：往 `data\inbox.json` 写请求，程序自动执行（见下）

## 运行要求

- Windows 10 / 11（64 位）
- 无需安装 .NET 运行时（发布包自包含）
- 如自行从源码构建为「依赖框架」版本，则需要 [.NET 8 桌面运行时](https://dotnet.microsoft.com/download/dotnet/8.0)

## 下载与使用

1. 到 [Releases](../../releases) 下载 `LqikeTodo-v1.0.0.zip`（约 63 MB）
2. 解压到任意目录（例如 `D:\LqikeTodo\`）
3. 双击 **`待办日程.exe`** —— 就这样，没有安装步骤

**不需要安装 .NET 运行时**（发布包是自包含单文件，运行时已打包进去），
不需要联网、不需要注册账号。

数据会在程序旁边的 `data\` 目录里自动生成，**绿色便携**，删目录即卸载。
换电脑时把整个文件夹拷走即可。

> 首次运行如果弹出「Windows 已保护你的电脑」（程序未购买代码签名证书），
> 点「更多信息」→「仍要运行」即可，只需一次。

## 数据在哪里

```
<程序目录>\data\
├─ todos.json        任务数据（唯一重要的文件，记得备份）
├─ ui.json           窗口位置 / 透明度 / 背景设置
├─ inbox.json        给 AI 用的投递箱
└─ *.log             日志
```

`data\todos.json` 在**首次运行**时就会生成（空列表），不用等第一条任务。

窗口位置按**「显示器 + 比例位置」**记忆（`ui.json` 里的 `mon` / `px` / `py`），
不是绝对坐标，所以换屏幕、改缩放都不会跑出屏幕；显示器不在了会自动回到主屏。
实在找不到窗口时，删掉 `data\ui.json` 即可复位。

## 给 AI 的接口（投递箱）

不需要端口、不需要 token，**往 `data\inbox.json` 写一个数组**即可：

```json
[
  { "op": "add", "title": "线性代数作业", "due": "2026-12-16 12:00",
    "subs": ["写 1-5 题", "拍照", "交到学习通"] },
  { "op": "done", "match": "城市地理学第三次作业" },
  { "op": "del",  "match": "无人机" }
]
```

支持的 `op`：`add` / `done` / `update` / `del`（删除只进回收站）。
执行结果写在 `data\inbox.result.json`，字段说明见 `data\inbox.schema.json`。

## MCP 壳（给 AI Agent 用）

`mcp/todo_inbox_mcp.py` 是一个**单文件、零依赖**（只用 Python 标准库）的 MCP server，
把 MCP 调用翻译成「往 `data/inbox.json` 写一个数组」，**挂件本体零改动**。
任何支持 MCP 的客户端（Claude Desktop / Cursor / 自建 Agent）都能直接挂上：

```json
{
  "mcpServers": {
    "todo-inbox": {
      "command": "python",
      "args": ["mcp/todo_inbox_mcp.py", "--data-dir", "<挂件的 data 目录>"]
    }
  }
}
```

对外只暴露一个工具 `submit_ops`，参数与 `data/inbox.schema.json` 完全一致
（add / done / update / del，`match` 按标题模糊匹配）。详见 [mcp/README.md](mcp/README.md)。

## 从源码构建

```powershell
dotnet build -c Release .\src\LqikeTodo\LqikeTodo.csproj
dotnet publish -c Release -r win-x64 --self-contained false -o out `
  .\src\LqikeTodo\LqikeTodo.csproj
```

自包含单文件（不要求用户装 .NET，约 68 MB）：

```powershell
dotnet publish -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -o out-selfcontained `
  .\src\LqikeTodo\LqikeTodo.csproj
```

## 说明 / 限制

- 未做代码签名，首次运行 Windows 可能提示「未知发布者」
- 只支持 Windows（WPF 限制）
- 界面无国际化，仅中文

## 许可 / 授权说明

本项目采用 **GNU General Public License v3.0（GPL-3.0）** 发布，完整条款见 [LICENSE](LICENSE)。

**一句话版：**

- ✅ 可以免费用、随便改、自己用、发给别人
- ✅ 可以拿来赚钱（收费分发、技术支持都行）
- ⚠️ 但**分发时必须一起开源**（衍生作品同样用 GPL-3.0，不能改成闭源）
- ✅ **自己公司内部用、改完不对外发** → 不算分发，无需开源
- ❌ 想**闭源商用**（不公开源码）→ 需要单独取得作者的商业授权

**需要闭源商用 / 企业集成？**
请联系作者获取商业授权（dual licensing）。已有版本一经 GPL 授权不可撤回，商业授权只对另行签订的版本生效。

```
待办 · 日程 (Todo Widget)
Copyright (C) 2026 lqtsssike

This program is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.
```

**关于贡献**
本项目保留商业授权通道。如提交代码（Pull Request），请在描述中确认同意作者在 GPL-3.0 之外另行授权你的贡献；否则合并后无法单独用于商业授权。

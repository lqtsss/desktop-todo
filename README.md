# 待办 · 日程（lqiketodo）

**一张贴在桌面上的便签**：0.25 MB，双击就用，不联网、不登录、不要账号。
日历 + 待办 + 日程三合一，支持接入任何第三方 AI 写入任务。

> Windows 10/11 · C# / WPF / .NET 8 · 零第三方依赖 · GPL-3.0
> [English](README.en.md)

![主界面](docs/screens/1-main.png)

## 它是什么样的

**便签**　无边框、可拖、可置顶、透明度可调，颜色和背景随你。
**挂件**　拖到屏幕边缘自动吸附；鼠标离开自动收成侧边细条，碰一下又弹开。
**简易**　不含项目、看板、标签体系，只保留三块内容：月历、待办、日程。

| 收成细条 | 设置面板 |
|---|---|
| ![细条](docs/screens/2-slim.png) | ![设置](docs/screens/3-settings.png) |

## 卖点一览

| | |
|---|---|
| **完成进度** | 任务可拆子项，勾一个自动算 `0/4`、`2/3`，进度一眼看到 |
| **截止日期** | 显示「剩余 3天18小时」，逾期标红「已逾期 6小时」 |
| **可指向文件** | 任务和日程能挂上本地文件（📎），点一下打开 |
| **自定义背景** | 8 个预设色 + 任意 HEX + 本地背景图 + 暗度滑条 |
| **支持接入任何第三方 AI** | 标准文件接口 + MCP 服务器：任何 AI 或脚本都能写入任务，无需端口与密钥 |
| **月历三色点** | 蓝色为待办、紫色为日程、红色为逾期，月度安排一目了然 |
| **回收站** | 删除不硬删，能恢复、能彻底清 |
| **绿色便携** | 数据就是 `data\` 一个文件夹，拷走即备份，删掉即卸载 |

## 下载

| 文件 | 大小 | 说明 |
|---|---|---|
| **lqiketodo-*-standalone.zip** | ~63 MB | **推荐**。自带 .NET 运行时，解压双击 `待办日程.exe` 就能用，不装任何东西 |
| **lqiketodo-*-framework.zip** | ~0.3 MB | 体积小，需先装 [.NET 8 桌面运行时](https://dotnet.microsoft.com/download/dotnet/8.0) |

下载：[Releases](../../releases)

> 首次运行若提示「Windows 已保护你的电脑」（未购买代码签名证书），点「更多信息」→「仍要运行」即可，只需一次。

## 让 AI 来写任务

> **match 只接受唯一命中**：同名任务多于一条会报错并列出候选 id，不会动错。

> **给 AI 的优先级**：客户端支持 MCP 就优先用工具 `submit_ops`（有校验、有回执）；
> 不支持就退回下面的投递箱，效果一样。

**方式一：投递箱（不用任何依赖）**

往 `data\inbox.json` 写一个数组即可，软件自动执行并清空：

```json
[
  { "op": "add", "title": "线性代数作业", "due": "2026-12-16 12:00",
    "subs": ["写 1-5 题", "拍照", "交到学习通"] },
  { "op": "done", "match": "城市地理学第三次作业" },
  { "op": "del",  "match": "无人机" }
]
```

`add` / `done` / `update` / `del`，`match` 按标题模糊匹配，不记 id 也行。
回执看 `data\inbox.result.json`，字段说明见 `data\inbox.schema.json`。

**方式二：MCP 壳（给支持 MCP 的 Agent）**

[mcp/todo_inbox_mcp.py](mcp/todo_inbox_mcp.py) 是单文件、零依赖的 MCP server，
把 MCP 调用翻译成上面那个数组，**挂件本体零改动**：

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

## 数据在哪里

```
<程序目录>\data\
├─ todos.json        任务数据（唯一重要的文件，记得备份）
├─ ui.json           窗口位置 / 透明度 / 背景设置
├─ inbox.json        给 AI 用的投递箱
└─ *.log             日志
```

`data\todos.json` 首次运行就会生成（空列表）。窗口位置按**「显示器 + 比例位置」**记忆，
换屏、改缩放都不会跑出屏幕；万一找不到窗口，删掉 `data\ui.json` 即可复位。

## 适合谁 / 不适合谁

**适合**：想要一个常驻桌面的轻量清单；数据必须在自己电脑上；想让自己用的 AI 帮忙记任务。

**不适合**：需要多端同步、多人协作、复杂任务依赖关系的场景；此类需求建议使用完整的任务管理系统（例如 [NextTodo](https://github.com/JunieXD/NextTodo)）。

## 从源码构建

```powershell
dotnet build -c Release .\src\LqikeTodo\LqikeTodo.csproj
dotnet publish -c Release -r win-x64 --self-contained false -o out .\src\LqikeTodo\LqikeTodo.csproj
```

自包含单文件（不要求用户装 .NET，约 68 MB）：

```powershell
dotnet publish -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -o out-selfcontained `
  .\src\LqikeTodo\LqikeTodo.csproj
```

## 许可 / 授权说明

本项目采用 **GNU General Public License v3.0（GPL-3.0）**，完整条款见 [LICENSE](LICENSE)。

- ✅ 可免费使用、修改、自用或分发（遵循 GPL-3.0）
- ✅ 可以拿来赚钱（收费分发、技术支持都行）
- ⚠️ 但**分发时必须一起开源**（衍生作品同样用 GPL-3.0，不能改成闭源）
- ✅ 自己公司内部用、改完不对外发 → 不算分发，无需开源
- ❌ 想**闭源商用**（不公开源码）→ 需要单独取得作者的商业授权

```
待办 · 日程 (lqiketodo)
Copyright (C) 2026 lqtsss

This program is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.
```

**贡献**：提交 PR 请确认同意作者在 GPL-3.0 之外另行授权你的贡献，以便保留商业授权通道。
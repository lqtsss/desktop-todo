# 待办 · 日程（Yuike Todo）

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

- Windows 10 / 11
- [.NET 8 桌面运行时](https://dotnet.microsoft.com/download/dotnet/8.0)（Desktop Runtime）

## 下载与使用

1. 到 [Releases](../../releases) 下载 `YuikeTodo-*-portable.zip`
2. 解压到任意目录（例如 `D:\待办日程\`）
3. 双击 `待办日程.exe`

数据会在程序旁边的 `data\` 目录里自动生成，**绿色便携**，删目录即卸载。

﻿## 数据在哪里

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

## 从源码构建

```powershell
dotnet build -c Release .\src\YuikeTodo\YuikeTodo.csproj
dotnet publish -c Release -r win-x64 --self-contained false -o out `
  .\src\YuikeTodo\YuikeTodo.csproj
```

自包含单文件（不要求用户装 .NET，约 68 MB）：

```powershell
dotnet publish -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -o out-selfcontained `
  .\src\YuikeTodo\YuikeTodo.csproj
```

## 说明 / 限制

- 未做代码签名，首次运行 Windows 可能提示「未知发布者」
- 只支持 Windows（WPF 限制）
- 界面无国际化，仅中文

## 许可

本项目采用 **GNU General Public License v3.0**（GPL-3.0）发布，见 [LICENSE](LICENSE)。

这意味着：你可以自由使用、修改、分发，但**分发的衍生作品也必须以 GPL-3.0 开源**，
不能闭源后再发布。

`
待办 · 日程 (YuikeTodo)
Copyright (C) 2026 Yuike

This program is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.
`
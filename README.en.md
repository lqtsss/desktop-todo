# Todo · Schedule (lqiketodo)

**A sticky note pinned to your desktop.** 0.25 MB, double-click and it runs — no cloud, no login, no account.
Calendar + to-dos + schedule in one small window. Any third-party AI can write tasks into it.

> Windows 10/11 · C# / WPF / .NET 8 · zero third-party dependencies · GPL-3.0
> [中文](README.md)

![Main window](docs/screens/1-main.png)

## What it is

- **Sticky note** — borderless, draggable, always-on-top, adjustable opacity; colors and wallpaper are yours.
- **Desktop widget** — snaps to a screen edge when dropped near it; hides into a slim side bar when the mouse leaves, pops back on hover.
- **Simple** — no projects, no kanban, no tag system. Just three things: month calendar, to-dos, schedule.

| Slim mode | Settings |
|---|---|
| ![Slim](docs/screens/2-slim.png) | ![Settings](docs/screens/3-settings.png) |

## Features

| | |
|---|---|
| **Sub-task progress** | Split a task into sub-items; ticking one shows `0/4`, `2/3` automatically |
| **Due dates** | Shows "3 days 18 hours left", turns red once overdue |
| **Attach files** | Tasks and events can link local files (📎) — click to open |
| **Custom background** | 8 presets + any HEX color + local image + dim slider |
| **Works with any third-party AI** | Standard file interface plus an MCP server: any agent or script can add tasks, no port or API key needed |
| **Three-color calendar** | Blue = to-do, purple = event, red = overdue |
| **Recycle bin** | Deletes are recoverable; empty it when you mean it |
| **Portable** | All data lives in `data\`; copy the folder to back up, delete it to uninstall |

## Download

| File | Size | Notes |
|---|---|---|
| **lqiketodo-*-standalone.zip** | ~63 MB | **Recommended.** Bundles the .NET runtime — unzip and double-click `待办日程.exe` |
| **lqiketodo-*-framework.zip** | ~0.3 MB | Small; requires [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) |

Get it from [Releases](../../releases).

> Windows SmartScreen may warn about an unknown publisher (no code-signing certificate). Click *More info → Run anyway*; it only asks once.

## Let AI write your tasks

> **For agents: prefer MCP.** If your client supports MCP and the `todo-inbox` server is
> attached, call the `submit_ops` tool — it validates arguments and returns a structured receipt.
> Otherwise fall back to the inbox file below; the effect is identical.

**Option 1 — the inbox file (no dependencies at all)**

Write an array into `data\inbox.json`; the app executes it and clears the file:

```json
[
  { "op": "add", "title": "Linear algebra homework", "due": "2026-12-16 12:00",
    "subs": ["Problems 1-5", "Photo", "Submit"] },
  { "op": "done", "match": "Geography report" },
  { "op": "del",  "match": "Drone" }
]
```

Operations: `add` / `done` / `update` / `del`. `match` does fuzzy title matching, so no IDs needed.
Receipts go to `data\inbox.result.json`; the schema is `data\inbox.schema.json`.

**Option 2 — MCP server (for MCP-capable agents)**

[mcp/todo_inbox_mcp.py](mcp/todo_inbox_mcp.py) is a single-file, dependency-free MCP server that
translates MCP calls into the array above. **The app itself is untouched.**

```json
{
  "mcpServers": {
    "todo-inbox": {
      "command": "python",
      "args": ["mcp/todo_inbox_mcp.py", "--data-dir", "<app data directory>"]
    }
  }
}
```

## Where the data lives

```
<app folder>\data\
├─ todos.json        tasks (the only file that matters — back it up)
├─ ui.json           window position / opacity / background
├─ inbox.json        the AI inbox
└─ *.log             logs
```

`todos.json` is created on first run (empty list). Window position is stored as
*monitor name + relative position*, so changing displays or DPI scaling never strands the window off-screen.
If you ever lose it, delete `data\ui.json` to reset.

## Good fit / bad fit

**Good fit**: you want a tiny always-visible checklist; your data must stay on your own machine; you want your AI assistant to add tasks for you.

**Bad fit**: multi-device sync, team collaboration, dependency graphs — a full system like [NextTodo](https://github.com/JunieXD/NextTodo) does that better.

## Build from source

```powershell
dotnet build -c Release .\src\LqikeTodo\LqikeTodo.csproj
dotnet publish -c Release -r win-x64 --self-contained false -o out .\src\LqikeTodo\LqikeTodo.csproj
```

Self-contained single file (~68 MB, no runtime required for users):

```powershell
dotnet publish -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -o out-selfcontained `
  .\src\LqikeTodo\LqikeTodo.csproj
```

## License

**GNU General Public License v3.0** — see [LICENSE](LICENSE).

- ✅ Free to use, modify, share, even sell
- ⚠️ But if you distribute it, the derived work must be open source under GPL-3.0
- ✅ Internal use inside a company is not distribution — no obligation to publish
- ❌ Closed-source commercial use requires a separate commercial license from the author

```
Todo · Schedule (lqiketodo)
Copyright (C) 2026 lqtsss

This program is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.
```
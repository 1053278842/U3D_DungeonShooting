# 整理记录

## 原始状态

`E:\tablescreen\Dungeon shooting` 是 Unity 2019.3.2f1 工程，带 `Library` 缓存，没有 README、文档和 Release。工程本身只完成到「TileMap 房间 + 角色移动」。

## 这次做的

| 改动 | 说明 |
| --- | --- |
| 剔除缓存 | 只保留 `Assets`、`ProjectSettings`、`Packages` |
| `.gitignore` | 忽略 Unity 生成目录和构建产物 |
| `Assets/Editor/BuildDungeon.cs` | 命令行构建入口 |
| `build.ps1` | 调 Unity batchmode 构建 |
| `Assets/Capture/CaptureDriver.cs`、`Assets/Editor/BuildCapture.cs` | 录制用：带 `-capture` 启动时截图，并让 `player` 绕圈移动，便于生成 GIF |
| `README.md` | 落地页，含「开发时间与经验」，如实标注未完成 |
| `docs/` | 运行、原理、本记录 |

## 没有改的部分

- 场景、脚本、Tile、素材全部保持原样。
- 没有补射击/敌人玩法——这是原工程的状态。
- 没有升级 Unity 版本，`ProjectVersion.txt` 仍是 `2019.3.2f1`。
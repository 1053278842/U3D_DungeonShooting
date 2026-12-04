# U3D_DungeonShooting

**用 TileMap 拼一间地牢，先让角色走起来。**

2021 年 11 月做的地牢射击练习：用 Unity 的 TileMap 搭房间、切像素素材、写角色移动。名字里有「shooting」，但这一版只完成了场景和移动，射击和敌人是后来没补上的部分。

![场景截图](docs/images/gameplay.gif)

## 开发时间与经验

| 项 | 内容 |
| --- | --- |
| 开发时间 | 2021 年 11 月（大三上） |
| 起点 | 想做一个俯视角地牢射击，先搭场景和角色 |
| 技术栈 | Unity 2019.3.2f1、C#、2D TileMap、Sprite |
| 规模 | 1 个场景、1 个脚本、2 张图 + 一组 Tile 资源 |

**当时学到的东西**

- TileMap 的工作流：调色板、Tile 资源、按格子刷墙和地板；
- 2D 角色移动：`Rigidbody2D.velocity` + `GetAxisRaw`；
- 角色朝向：按水平输入翻转 `localScale.x`；
- 像素图导入设置：Point 过滤、每单位像素数。

**现在回看**

- 这是四个 Unity 项目里最不完整的一个：只有移动，没有射击、敌人和关卡目标；
- 适合当「TileMap 入门 + 2D 移动」的最小示例，不适合当完整游戏；
- 真正的地牢玩法后来在 `U3D_RoguelikeMap` 里继续练。

## 这是什么

一个 2D 俯视角地牢房间：地板、四面墙、一个可移动的像素角色。方向键 / WASD 控制角色在房间里走动，仅此而已。

## 能干什么

- **看 TileMap 怎么搭房间**：`Assets/TileMap` 里有地板和墙的 Tile 资源，场景用 `Grid` 刷出来。
- **看最小 2D 移动**：`playercontroller.cs` 只有 30 行，`Rigidbody2D` + `GetAxisRaw`。
- **当改关卡起点**：换 Tile 或改房间尺寸，就是新的地牢。

## Quick Start

**直接玩**

1. 从 [Release](https://github.com/1053278842/U3D_DungeonShooting/releases) 下载 `DungeonShooting-1.0.0.exe`
2. 解压后运行 `DungeonShooting.exe`

**用 Unity 打开**

1. 安装 Unity **2019.3.2f1**（2020.3 也能打开）
2. Unity Hub → Add → 选本仓库目录
3. 打开 `Assets/Scenes/SampleScene.unity`，点 Play

**命令行构建**

```powershell
.\build.ps1 -Unity "C:\Program Files\Unity\Hub\Editor\2019.3.2f1\Editor\Unity.exe"
```

## 怎么玩

| 操作 | 说明 |
| --- | --- |
| `WASD` / 方向键 | 在房间里移动 |
| 左右移动 | 角色会翻转朝向 |

没有敌人、没有子弹、没有目标——这一版只到「能走」为止。

## 工程结构

```
Assets/
├── Scenes/SampleScene.unity   # 地牢房间
├── playercontroller.cs        # 角色移动
├── player.png                 # 角色贴图
├── bg.png                     # 背景
└── TileMap/                   # 地板、墙的 Tile 资源
```

## 怎么实现的

```mermaid
flowchart LR
    A["TileMap 调色板"] --> B["Grid 刷地板/墙"]
    C["playercontroller.cs"] --> D["Rigidbody2D.velocity"]
    D --> E["角色移动"]
    E --> F["localScale.x 翻转朝向"]
```

- 房间用 `Grid` + `Tilemap` 两层：一层地板、一层墙。
- 角色挂 `Rigidbody2D`，`velocity` 直接由输入决定，没有加速度和摩擦。
- 按水平输入的正负翻转 `localScale.x`，实现左右朝向。

## 文档

- [怎么运行](docs/getting-started.md)：Unity 版本、打开、构建
- [实现原理](docs/architecture.md)：TileMap、移动、素材
- [整理记录](docs/changes.md)：相对原工程的改动

## 说明

- 这是一个**未完成的练习**，仓库如实保留原样，没有额外补射击功能。
- 素材是练习用的像素图，版权归原作者。
- 构建产物未签名，Windows 可能提示未知发布者。
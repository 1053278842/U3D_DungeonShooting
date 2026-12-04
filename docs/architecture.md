# 实现原理

## 场景

`SampleScene` 里有：

| 对象 | 作用 |
| --- | --- |
| `Main Camera` | 正交相机，固定俯视 |
| `Grid` | TileMap 容器 |
| `floor` | 地板层 |
| `walls` / `wall_l` / `wall_t` / `wall_d` / `wall_r` | 四面墙和墙的 TileMap |
| `player` | 角色，挂 `playercontroller` 和 `Rigidbody2D` |

## 角色移动

`playercontroller.cs` 全文核心：

```csharp
float h = Input.GetAxisRaw("Horizontal");
float v = Input.GetAxisRaw("Vertical");
rb.velocity = new Vector2(h * Time.deltaTime * moveSpeed, v * moveSpeed * Time.deltaTime);
if (h != 0) transform.localScale = new Vector3(h, 1, 1);
```

- 没有加速度/摩擦力，输入直接映射成速度；
- 水平输入不为 0 时翻转 `localScale.x`；
- 碰撞由 `Rigidbody2D` + `Collider2D` 处理。

## TileMap

- `Assets/TileMap` 下是一组 `*.asset` Tile 资源，对应地板和墙；
- 场景里用 `Grid` 刷成房间，墙用碰撞体挡住角色；
- 想改房间大小或形状，直接在 Unity 里刷 Tile。

## 素材

| 文件 | 用途 |
| --- | --- |
| `bg.png` | 背景 |
| `player.png` | 角色贴图 |
| `TileMap/*.asset` | 地板、墙的 Tile |

## 版本

`ProjectSettings/ProjectVersion.txt`：`2019.3.2f1`。
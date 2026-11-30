# 狸奴丹坊（Linu Danfang）

一个以「炼丹 + 经营」为核心的单机小游戏原型：在市场买药材、接订单，进入 3D 炼丹场景拼出 3×3 阴阳丹图，炼制丹药、提交订单换钱，完成四天的订单。

- 引擎：**Unity 2022.3.62f3c1（中国版）**
- 渲染：Built-in Render Pipeline
- UI：uGUI + TextMeshPro
- 语言：C#（中文类名/字段名，便于策划对照）

## 玩法

1. **市场**：购买药材；查看当天三个订单。
2. **订单**：每单需要一种或多种丹药，满足后提交获得「钱」。
3. **炼丹**：点击订单的「去炼丹」进入 3D 场景；拖拽 3×3 药材卡到丹炉，拼成目标丹图。
   - 空格会被药材赋属性；同属性相叠会反转；异属性不变。
   - 拼好后点「炼丹」按丹药配方消耗药材并产出丹药。
4. **回市场**提交订单；当天三单提交完可进入下一天（共 4 天）。

## 运行

1. 用 Unity Hub 以 **2022.3.62f3c1** 打开本目录。
2. 打开主场景 `Assets/using UnityEngine;.unity`。
3. 点击 Play。

主场景默认显示菜单页（仓库 / 市场 / 炼丹）。

## 工程结构

| 目录 | 说明 |
|---|---|
| `Assets/框架/` | 页面管理、存档、仓库/市场/订单面板 |
| `Assets/炼丹/阴阳斗法/` | 炼丹玩法、丹药/订单数据、订单服务、场景构建器 |
| `Assets/Resources/丹药/` | 丹药数据资产（运行时加载） |
| `Assets/Resources/订单/` | 订单数据资产（运行时加载） |
| `Assets/炼丹/药材/阴阳/` | 药材数据资产 |
| `Assets/Editor/` | 三个数据编辑器窗口与自定义 Inspector |
| `Assets/Scenes/炼丹.unity` | 3D 炼丹场景 |

更完整的程序说明见 **[程序说明.md](程序说明.md)**。

## 编辑器工具

菜单栏：

- **工具 → 炼丹数据 → 丹药编辑器 / 订单编辑器 / 药材编辑器**
- **工具 → 基础框架 → 重构主界面**
- **工具 → 阴阳炼丹 → 生成炼丹场景 / 把炼丹按钮接入新场景**

## 存档

运行时存档位于：

```
Application.persistentDataPath/阴阳丹坊_存档.json
Windows: %USERPROFILE%\AppData\LocalLow\DefaultCompany\My project (3)\阴阳丹坊_存档.json
```

删除该文件即可重置进度。

## 第三方资源与授权注意

- `Assets/字体/DENG*.TTF`：等线（DengXian）字体，**随 Microsoft Office 分发，公开发布前请确认授权**；若公开仓库，建议替换为可再分发的开源中文字体（如 Noto Sans SC）。
- `Assets/字体/TextMesh Pro/`：Unity TextMesh Pro 示例与资源（Unity Companion License）。
- `Assets/Packages/lunar-csharp.1.6.8/`：lunar-csharp（农历库）。
- `Assets/NuGet/`：NuGetForUnity。

> 如果计划公开仓库，建议先处理字体授权，或把仓库设为 Private。

## License

未指定（如需开源请补充 LICENSE）。

# 架构设计

## 目录结构

```
UIFramework/                      ← 框架类库（零加载器依赖）
├── UiFramework.cs                ← 门面：静态 API + 面板注册 + 存取
├── UiController.cs               ← MonoBehaviour：绘制循环、输入、光标、自动保存
├── UiStyles.cs                   ← 深色主题样式集（可整体重建）
├── TextureFactory.cs             ← 运行时纹理生成（纯色/圆角/描边）
├── Settings/                     ← 设置项抽象与内置实现
│   ├── ISetting.cs               （接口 + SettingBase 基类）
│   ├── BoolSetting.cs
│   ├── NumberSetting.cs
│   └── KeybindSetting.cs
├── Models/                       ← 数据模型
│   ├── UiModule.cs               （模块：开关 + 设置列表 + 子窗口 + 热键）
│   └── UiPanel.cs                （面板：窗口矩形 + 滚动位置）
└── Persistence/
    └── ConfigSerializer.cs       ← JSON 存取（容错，见 Persistence.md）
```

**解耦原则**：`UIFramework` 命名空间不出现任何 `UnityModManager`/`MelonLoader` 类型；加载器相关的生命周期由各 mod 自己的适配层（在各自的仓库里实现）转换。

## 生命周期

```
Mod Load (UMM 入口)
  ├─ UiFramework.Initialize("seed")      # 窗口 ID 基数
  ├─ UiFramework.SetSaveFile(path)
  ├─ 构建面板                            # CreatePanel + AddModule (fluent)
  └─ UiFramework.Load()                  # 恢复配置（触发模块级回调）

Mod OnToggle(true)  → UiFramework.Register()    # 创建 UiFramework_Holder GameObject
  └─ UiController.Awake()                         # 补发窗口 ID（含之后新建的模块）
  └─ UiController.Update()                        # 每帧：热键/绑定键/光标/防抖保存
  └─ UiController.OnGUI()                         # 每帧：绘制面板与子窗口

Mod OnToggle(false) → Save() + Unregister()
游戏退出             → UiController.OnApplicationQuit() → Save()
```

## 绘制循环（OnGUI）

```
OnGUI()
 ├─ ShowGUI == false → 直接返回
 ├─ 首次 → UiStyles.Init()（生成纹理与样式）
 ├─ GUI.depth = -9999                          # 置顶绘制
 ├─ GUI.matrix = 缩放(UIScale)                  # 全局缩放，退出前备份/恢复
 ├─ HandleKeybindInput()                       # 捕获处于 IsBinding 的按键
 ├─ 循环①：主面板
 │    before = panel.WindowRect
 │    panel.WindowRect = GUILayout.Window(窗口ID, rect, DrawPanelContent, "", WindowStyle)
 │    if (rect != before) RequestSave()        # 拖拽后标记保存
 ├─ 循环②：子窗口（后绘制 → 叠在主面板之上）
 │    每个 IsWindowOpen 的模块 → GUILayout.Window(子窗口ID, ...)
 └─ GUI.matrix = 恢复
```

### 主面板内容（DrawPanelContent）

```
Vertical
 ├─ 标题（22px）
 ├─ BeginScrollView(ScrollPos, Height(420))    # 模块列表，超高滚动
 │    Vertical
 │      每个模块：GetRect(文本, 按钮样式, Height(24))
 │        左键 → 切换 Enabled
 │        右键 → 切换 IsWindowOpen，打开时定位子窗口到主面板右侧 +10px
 │      Space(2)
 └─ DragWindow(Rect(0,0,宽,30))                # 标题栏拖拽区域
```

### 子窗口内容（DrawSubSettingsWindow）

标题 + X 关闭按钮 → 描述（自动换行）→ 逐项 `setting.DrawUI(styles)`。

## 窗口 ID 种子化

IMGUI 要求窗口 ID 在**整个 OnGUI 上下文**唯一。多个 mod 共用框架时若都用 `0,1,2...` 会冲突。框架做法：

```
idBase = (seed字符串哈希 % 999983) * 1024
windowID = idBase + 自增计数
```

`Initialize(seed)` 设置基数；面板与子窗口的 ID 在创建/注册时用 `NextWindowId()` 分配。保证不同 mod（不同 seed）的 ID 区间互不相交。

## 事件链与自动保存

```
设置项 Value 赋值（变化才触发）
   → setting.Changed(ISetting)
   → UiModule.OnSettingChanged → module.Changed(UiModule)
      → UiFramework.RequestSave()        # 标记 _dirty
      → 用户回调（OnChanged）
模块 Enabled 赋值（变化才触发）
   → module.EnabledChanged → 用户回调
   → module.Changed → RequestSave() → 用户回调
```

保存由 `UiController.Update` 防抖触发：`_dirty && 距上次保存 ≥ 1s` 才写盘；`OnApplicationQuit` 与 mod 关闭时立即保存兜底。拖拽窗口（rect 变化）也会 `RequestSave()`。

## 样式与纹理

- 全部纹理**运行时生成**（`TextureFactory`），无美术资源依赖：
  - `CreateRounded`：圆角带 1px 抗锯齿过渡，可选描边（窗口 8px 半径）
  - `CreateSolid`：1×1 纯色（按钮、输入框底）
  - `CreateBordered`：checkbox 的 16×16 白芯描边
- 纹理标记 `DontUnloadUnusedAsset`，防止场景切换时被 Unity 卸载导致样式变黑
- `UiStyles.Rebuild()` 可整体重建（换肤后刷新）
- 样式统一设置 hover/active/on* 状态，避免 IMGUI 默认高亮盖住自定义底图

## 输入与光标

| 输入                   | 处理位置                        | 行为                                               |
| -------------------- | --------------------------- | ------------------------------------------------ |
| F8（ToggleKey）        | `Update`                    | 切换 `ShowGUI`                                     |
| 模块 Bind 键            | `Update`（HandleGlobalBinds） | 全局开关对应模块（绑定中不触发）                                 |
| 任意键（有设置处于 IsBinding） | `OnGUI`（HandleKeybindInput） | 完成/取消按键绑定，`e.Use()` 吞掉事件                         |
| 光标                   | `Update`（HandleCursor）      | 显示时强制 `visible=true + lockState=None`，隐藏时恢复进入前状态 |

## 多窗口防干扰

- 主面板先绘制、子窗口后绘制 → 子窗口永远叠在主面板上
- `GUI.depth = -9999` → 框架界面盖过游戏 UI
- 窗口 ID 种子化 → 多 mod 互不干扰（见上）

## 兼容性约束

- C# 版本 7.3（旧式 csproj 未设 LangVersion）：禁用 target-typed new、switch 表达式、nullable 引用类型等新语法
- 每个 `.cs` 必须在 csproj 的 `<Compile Include>` 显式登记
- .NET Framework 4.8.1；`UnityEngine.InputLegacyModule` 提供 `Input` API（新版输入系统下仍可用）

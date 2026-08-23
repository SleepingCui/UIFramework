# API 参考

所有公开类型位于命名空间 `UIFramework` 下（子命名空间 `UIFramework.Models` / `UIFramework.Settings` / `UIFramework.Persistence`）。

## 目录

- [UiFramework（静态门面）](#uiframework静态门面)
- [UiPanel（面板）](#uipanel面板)
- [UiModule（模块）](#uimodule模块)
- [ISetting / SettingBase（设置项抽象）](#isetting--settingbase设置项抽象)
- [BoolSetting](#boolsetting)
- [NumberSetting](#numbersetting)
- [KeybindSetting](#keybindsetting)
- [UiStyles（样式集）](#uistyles样式集)
- [TextureFactory（纹理工厂）](#texturefactory纹理工厂)
- [行为约定与常量](#行为约定与常量)

---

## UiFramework（静态门面）

静态入口，负责初始化、面板注册、显隐、缩放、热键与持久化。

### 属性

| 成员 | 类型 | 说明 |
|---|---|---|
| `ToggleKey` | `KeyCode` | 全局显隐热键，默认 `KeyCode.F8`（可读写） |
| `UIScale` | `float` | UI 缩放（0.5~2.0），经 `GUI.matrix` 实现；赋值即标记待保存 |
| `ShowGUI` | `bool` | 界面当前是否显示（可读写） |
| `IsRegistered` | `bool` | 控制器是否已注册（mod 启用状态，只读） |
| `SaveFile` | `string` | 配置文件路径（只读，由 `SetSaveFile` 设置） |
| `Panels` | `List<UiPanel>` | 已注册的全部面板（只读引用） |

### 方法

| 方法 | 说明 |
|---|---|
| `Initialize(string seed)` | 初始化框架。以 seed 生成窗口 ID 基数（`hash % 999983 * 1024`），**须在注册任何面板前调用一次**。多个 mod 用不同 seed 保证 IMGUI 窗口 ID 互不冲突 |
| `CreatePanel(string title, float x, float y)` | 创建并注册面板，立即分配窗口 ID，返回 `UiPanel` |
| `Register()` | 注册控制器：创建常驻 `GameObject("UiFramework_Holder")` 并挂载 `UiController` |
| `Unregister()` | 注销控制器并销毁挂载对象 |
| `Toggle()` | 切换界面显隐（等价按热键） |
| `SetSaveFile(string path)` | 指定配置文件路径 |
| `Save()` | 立即将当前状态写入配置文件 |
| `Load()` | 从配置文件恢复 UIScale、面板位置、模块开关与设置值；文件不存在时静默跳过 |
| `RequestSave()` | 标记配置已变更（框架内部自动调用，供防抖保存） |
| `HasPendingSave()` | 是否有待保存的变更 |
| `NextWindowId()` | （internal）分配下一个种子化窗口 ID |

**典型调用顺序**：`Initialize → SetSaveFile → CreatePanel×N → Register → Load`。

---

## UiPanel（面板）

一个可拖拽、可滚动、可持久化位置的分类窗口。

| 成员 | 类型 | 说明 |
|---|---|---|
| `Title` | `string` | 面板标题（只读，同时是持久化时的字典键） |
| `WindowRect` | `Rect` | 窗口位置与大小。**位置会被持久化；尺寸由内容决定**，初始宽 160 |
| `WindowID` | `int` | IMGUI 窗口 ID，框架自动分配，勿手动修改 |
| `ScrollPos` | `Vector2` | 模块列表滚动位置，由控制器维护 |
| `Modules` | `List<UiModule>` | 面板内全部模块（只读引用） |

| 方法 | 说明 |
|---|---|
| `AddModule(UiModule module)` | 添加一个已构造的模块，返回该模块 |
| `AddModule(string name, string desc = "", bool enabled = false)` | 创建并添加模块（fluent 入口），返回该模块 |

---

## UiModule（模块）

一个功能开关：开关状态 + 一组设置项 + 右键弹出的设置子窗口 + 全局开关热键。

### 属性 / 字段

| 成员 | 类型 | 说明 |
|---|---|---|
| `Name` | `string` | 模块名（只读，持久化标识） |
| `Description` | `string` | 描述（只读，显示在子窗口第一行，自动换行） |
| `Enabled` | `bool` | 开关状态。赋值触发 `EnabledChanged` 再 `Changed`；与旧值相同则不触发 |
| `IsWindowOpen` | `bool` | 设置子窗口是否显示（右键切换） |
| `SubWindowID` | `int` | 子窗口 ID，框架自动分配 |
| `SubWindowRect` | `Rect` | 子窗口位置与大小（初始宽 240） |
| `Settings` | `List<ISetting>` | 模块内全部设置项（只读引用，含自动添加的 `Bind`） |
| `BindKeySetting` | `KeybindSetting` | 模块全局开关热键设置（自动创建、自动加入 Settings）。`Key != KeyCode.None` 时全局监听生效 |

### 事件

| 事件 | 签名 | 触发时机 |
|---|---|---|
| `Changed` | `Action<UiModule>` | 模块内任一设置变更或开关切换 |
| `EnabledChanged` | `Action<UiModule>` | 模块开关状态变化 |

> 模块构造后会自动把 `Changed` 接到 `UiFramework.RequestSave()`，因此任何变更都会进入防抖自动保存。

### Fluent 注册方法（均返回 `this`）

| 方法 | 说明 |
|---|---|
| `Bool(string name, bool defaultValue = false)` | 添加布尔开关 |
| `Number(string name, float defaultValue, float min, float max)` | 添加数值（限制在 [min, max]） |
| `Keybind(string name, KeyCode defaultKey = KeyCode.None)` | 添加按键绑定 |
| `AddSetting<T>(T setting) where T : ISetting` | 添加自定义设置项，返回它本身 |
| `OnChanged(Action<UiModule>)` | 订阅模块级变更回调 |
| `OnEnabledChanged(Action<UiModule>)` | 订阅开关变化回调 |

### 取值方法

| 方法 | 说明 |
|---|---|
| `GetBool(string name)` | 按名取布尔值，未找到返回 `false` |
| `GetNumber(string name)` | 按名取数值，未找到返回 `0f` |
| `GetKey(string name)` | 按名取按键，未找到返回 `KeyCode.None` |
| `Find<T>(string name) where T : ISetting` | 按名查找设置项，未找到返回 `default(T)` |

---

## ISetting / SettingBase（设置项抽象）

```csharp
public interface ISetting
{
    string Name { get; }
    event Action<ISetting> Changed;   // 值变化时触发（拖滑块时每帧都可能触发）
    void DrawUI(UiStyles styles);     // 在子窗口中绘制本设置项
    void Reset();                     // 重置为默认值
    object GetValue();                // 返回可序列化值（bool / float / string）
    void SetValue(object value);      // 从反序列化值恢复（兼容 JValue 包装类型）
}
```

`SettingBase` 提供 `Name`、`Changed` 与 `RaiseChanged()`，自定义设置项只需继承它并实现绘制/重置/取值四件套。

**扩展自定义设置项**（示例）：

```csharp
public class ColorSetting : SettingBase
{
    public ColorSetting(string name) : base(name) { }

    public override void DrawUI(UiStyles styles) { /* 自绘 */ }
    public override void Reset() { /* 恢复默认 */ }
    public override object GetValue() { return _color.r + "," + _color.g + "," + _color.b; }
    public override void SetValue(object v) { /* 解析字符串 */ }
}
```

---

## BoolSetting

| 成员 | 说明 |
|---|---|
| 构造 `BoolSetting(string name, bool defaultValue = false)` | — |
| `Value` (`bool`) | 当前值；赋值变化时触发 `Changed` |

绘制：名称 + 自定义复选框（16×16，选中态为白芯描边纹理）。

## NumberSetting

| 成员 | 说明 |
|---|---|
| 构造 `NumberSetting(string name, float defaultValue, float min, float max)` | 默认值会被 clamp 进 [min, max] |
| `Value` (`float`) | 当前值，始终 clamp 在 [Min, Max]；用 `Mathf.Approximately` 判等 |
| `Min` / `Max` (`float`) | 取值范围（只读） |

绘制：名称 + 整数文本框（32px）+ 滑块（60px）+ 重置按钮。输入框按整数显示（`Mathf.RoundToInt`）。

## KeybindSetting

| 成员 | 说明 |
|---|---|
| 构造 `KeybindSetting(string name, KeyCode defaultKey = KeyCode.None)` | — |
| `Key` (`KeyCode`) | 当前绑定按键；赋值变化时触发 `Changed` |
| `IsBinding` (`bool`) | 是否处于按键捕获状态（点击 `[...]` 进入） |

绘制：名称 + 绑定按钮（显示 `[F8]` / `None` / `[...]`）+ 重置按钮。捕获时按任意键完成绑定，**Esc 取消绑定（置为 `None`）**。

> 注意：仅 `UiModule.BindKeySetting`（即名为 `"Bind"` 的那个）被当作模块全局热键处理，其余 `KeybindSetting` 只做被动存储。

---

## UiStyles（样式集）

深色主题的 GUIStyle 集合，所有纹理运行时生成。控制器首次 OnGUI 时自动 `Init()`。

| 字段 | 说明 |
|---|---|
| `WindowStyle` / `SubWindowStyle` | 圆角窗口（半径 8、padding 8、半透明黑底 + 描边） |
| `HeaderStyle` | 标题（13px 粗体居中） |
| `ModuleOffStyle` / `ModuleOnStyle` | 模块按钮（12px，深灰 / 紫色） |
| `LabelStyle` / `DescriptionStyle` | 设置项名称 / 模块描述（灰字，描述自动换行） |
| `BindBtnStyle` / `ResetBtnStyle` | 绑定按钮 / 重置·关闭按钮 |
| `TextInputStyle` | 数值输入框 |
| `CheckboxOffStyle` / `CheckboxOnStyle` | 复选框未选 / 选中 |

| 方法 | 说明 |
|---|---|
| `Init()` | 生成全部纹理与样式 |
| `Rebuild()` | 释放纹理并重新生成（换肤后整体刷新） |
| `DestroyTextures()` | 释放全部纹理（纹理经 `Object.Destroy(Immediate)` 处理） |

## TextureFactory（纹理工厂）

运行时纹理生成，全部标记 `HideFlags.DontUnloadUnusedAsset` 防场景切换卸载。

| 方法 | 说明 |
|---|---|
| `CreateSolid(Color)` | 1×1 纯色纹理（Point 采样） |
| `CreateRounded(int w, int h, int radius, Color bg, Color? border = null, int borderWidth = 0)` | 圆角矩形，圆角带抗锯齿过渡；描边可选 |
| `CreateBordered(int size, Color borderCol, Color fillCol, int padding)` | size×size 矩形：外圈描边、内部填充（checkbox 用） |

---

## 行为约定与常量

| 约定 | 值 |
|---|---|
| 面板内容最大高度（超出滚动） | `MaxPanelContentHeight = 420` |
| 自动保存防抖间隔 | `AutoSaveInterval = 1.0s` |
| 窗口样式 padding | `RectOffset(8, 8, 8, 8)` |
| 面板初始宽度 | 160（由内容自适应） |
| 子窗口初始宽度 | 240 |
| 窗口 ID | `seed hash % 999983 * 1024 + 自增计数` |
| 绘制层级 | `GUI.depth = -9999`（置顶） |
| 缩放实现 | `GUI.matrix` 缩放 `UIScale`，随后备份/恢复 |
| 右键子窗口位置 | 主面板右侧 +10px 处，与主面板同高 |

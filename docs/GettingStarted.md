# 接入指南

以 **UnityModManager (UMM)** mod 为例，说明如何把 UIFramework 接进自己的 mod。MelonLoader / BepInEx 等加载器只需替换第 3 步的生命周期回调。

## 1. 工程配置

**方式 A（推荐）**：工程引用框架项目。

在旧式（非 SDK）csproj 中加入：

```xml
<ProjectReference Include="..\UIFramework\UIFramework.csproj">
  <Project>{F3A8D2E1-6B4C-4A9F-8E2D-5C7B9A1D4F6E}</Project>
  <Name>UIFramework</Name>
</ProjectReference>
```

构建后 `UIFramework.dll` 会自动带出到输出目录，UMM 会加载 mod 文件夹内的全部 DLL。

**方式 B**：直接引用已构建的 `UIFramework.dll`（HintPath 指向 `libs/`），把框架 DLL 手动拷贝进 mod 输出目录。

> **注意**：框架自身需引用 `UnityEngine.dll / CoreModule / IMGUIModule / InputLegacyModule / TextRenderingModule / Newtonsoft.Json.dll`，HintPath 指向你的游戏 libs 目录即可。

## 2. 入口：初始化与注册面板

`Load` 是 UMM 的入口（由 `info.json` 的 `EntryMethod` 指定，如 `MyMod.Main.Load`）。在此完成三件事：

```csharp
using UIFramework;

public static bool Load(UnityModManager.ModEntry modEntry)
{
    Mod = modEntry;

    // 初始化框架：seed 决定窗口 ID 基数（多个 mod 用不同 seed 防冲突）
    UIManager.Initialize("MyMod");

    // 指定配置文件路径（mod 安装目录下）
    UIManager.SetSaveFile(Path.Combine(modEntry.Path, "config.json"));

    // 注册面板与模块（见下一节），然后恢复已保存的配置
    BuildPanels();
    UIManager.Load();

    return true;
}
```

## 3. 注册面板与模块

框架的核心模型是 **面板（UIPanel）→ 模块（UIModule）→ 设置项（ISetting）** 三级结构：

```csharp
private static void BuildPanels()
{
    var combat = UIManager.CreatePanel("combat", "战斗", 50, 80);
    combat.AddModule("dmg", "显示伤害", "开启后屏幕上显示伤害数字", true)
          .Number("font_size", "字体大小", 16f, 8, 48)   // 数值：文本框 + 滑块 + 重置按钮
          .Bool("only_player", "仅玩家", true)           // 布尔：自定义复选框
          .Keybind("toggle", "开关", KeyCode.F)          // 按键：点击后按任意键捕获
          .OnChanged(m => Log("数值变了: " + m.GetNumber("font_size")))
          .OnEnabledChanged(m => Log("开关切换: " + m.Enabled));

    var misc = UIManager.CreatePanel("misc", "杂项", 300, 80);
    misc.AddModule("autosave", "自动保存", "演示模块")
        .Bool("auto_enabled", "启用", true);

    // 模块默认自带一个 Bind 按键设置（id 为 模块Id + "::bind"）：
    // 设置后可在游戏内随时全局开关该模块（主窗口右键模块 → 点击 [Bind] → 按下目标按键）
}
```

要点：

- `AddModule(id, name, desc, enabled)` 返回 `UIModule`，`Number/Bool/Keybind/OnChanged/OnEnabledChanged` 均返回自身，可无限链式
- **ID 即身份**：每个面板 / 模块 / 设置项的 `id` 必须全局唯一（空或重复时抛 `InvalidOperationException`），是 JSON 键与按 ID 取值的索引；`name` / `title` 只用于界面展示
- 取值用 `GetBool(id)` / `GetNumber(id)` / `GetKey(id)`，未找到时返回默认值
- 每个模块自动携带一个 `Bind` 按键设置（显示在子窗口第一项），用于全局开关热键

## 4. 生命周期接线

UMM 的 `Mod.OnToggle` 是「mod 启用/关闭」的开关，对应框架的注册/注销：

```csharp
private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
{
    if (value)
    {
        UIManager.Register();    // 创建常驻 GameObject + UIController（OnGUI 驱动）
    }
    else
    {
        UIManager.Save();        // 退出前落盘当前配置
        UIManager.Unregister();  // 销毁控制器
    }
    return true;
}
```

框架会自管以下内容，mod 无需参与：

- 全局显隐热键（默认 F8，`UIManager.ToggleKey` 可改）
- 界面显示时强制解锁光标并显示，隐藏时恢复
- 配置变更防抖自动保存（1 秒间隔）+ `OnApplicationQuit` 兜底保存
- 模块 `Bind` 键全局监听

> **MelonLoader 等其他加载器**：把 `OnToggle` 换成对应的 `OnLateInitializeMelon` / `OnModUnload` 等回调，调同样的三个方法（`Register()` / `Save()` / `Unregister()`）即可。

## 5. 构建与部署

```bash
# 构建框架库（本机无独立 MSBuild 时可用 dotnet SDK 构建解决方案）
dotnet build UIFramework.slnx -c Debug
```

框架库产出（`UIFramework/bin/Debug/`）：

```
UIFramework.dll     ← 框架库（供你的 mod 引用/分发）
```

你的 mod 部署时需保证输出目录包含：你的 mod DLL（ProjectReference 方式引用时会自动带出 `UIFramework.dll`）、`info.json`（`EntryMethod` 指向你的 `Load`）。将整个 mod 文件夹放入游戏的 `Mods/`（UMM）即可。构建产物核对 `0 错误` 后再分发。

## 6. 交互语义一览

| 操作 | 行为 |
|---|---|
| 左键点击模块 | 切换模块开关（样式：紫=开 / 深灰=关） |
| 右键点击模块 | 打开/关闭该模块的设置子窗口 |
| 拖拽标题栏 | 移动窗口（位置自动持久化） |
| 子窗口点 `[Bind]` 再按任意键 | 绑定全局热键（Esc 取消绑定） |
| 子窗口点 `R` | 恢复该设置项默认值 |
| 子窗口点 `X` | 关闭子窗口 |
| 按 F8 | 全局显示/隐藏界面 |

# 持久化

配置经 Newtonsoft.Json 存为 JSON 文件（路径由 `UiFramework.SetSaveFile` 指定，如 mod 安装目录下的 `config.json`）。

## 保存内容

| 数据 | 说明 |
|---|---|
| `UiScale` | UI 缩放（float） |
| 面板位置 `X` / `Y` | 每个面板的窗口左上角 |
| 模块 `Enabled` | 每个模块的开关状态 |
| 设置值 | 每个设置项的当前值（bool / float / KeyCode 字符串） |

面板按**标题**作字典键；模块按**数组**保存（模块名可能重复，避免字典键冲突）；设置按**名称**作字典键。

## JSON 结构示例

```json
{
  "UiScale": 1.0,
  "Panels": {
    "panel1": {
      "X": 50.0,
      "Y": 80.0,
      "Modules": [
        {
          "Name": "test1",
          "Enabled": true,
          "Settings": {
            "n1": 8.0,
            "toggle": true,
            "Bind": "F8"
          }
        }
      ]
    }
  }
}
```

## 保存触发时机

| 时机 | 说明 |
|---|---|
| **防抖自动保存** | 任何变更（设置值 / 模块开关 / 拖拽窗口）标记 dirty，`UiController.Update` 距上次保存 ≥ 1s 后写盘 |
| **OnApplicationQuit** | 游戏退出兜底，保证最后一次变更落盘 |
| **mod 关闭** | `OnToggle(false)` → `Save()` |
| **手动** | `UiFramework.Save()` 立即写盘 |

> 拖拽滑块时 `Changed` 每帧都可能触发，防抖保证不频繁写盘。

## 加载流程

`UiFramework.Load()`（mod 入口 Load 末尾调用）：

1. 文件不存在 → 静默跳过，全部使用代码默认值
2. 反序列化 `SaveRoot` → 按面板标题匹配已注册面板（未匹配则跳过）
3. 恢复面板 `WindowRect` 位置
4. 按模块名匹配模块（重名模块取**第一个**匹配项）→ 恢复 `Enabled` → 逐设置恢复
5. 设置恢复经 `setting.SetValue(kv.Value)`，最后统一恢复 `UIScale`

> 注意：加载会触发模块级 `Changed` / `EnabledChanged` 回调（即"恢复配置也会触发回调"，可通过挂 `OnChanged` 回调打印日志验证这一点）。若加载期间不需要回调，可在回调里判断初始化阶段。

## 容错策略

| 场景 | 行为 |
|---|---|
| 配置文件缺失 / 解析失败 | `Load` 返回 false，全部用默认值；`Debug.LogWarning` 记录 |
| 保存/写入异常 | `Save` 捕获异常，`Debug.LogWarning` 记录，不影响游戏 |
| 配置里有多余的面板/模块/设置 | 按名匹配失败则**跳过**，不报错 |
| 重名模块 | 模块按数组保存不冲突；加载时按序匹配（见上） |
| KeyCode 非法字符串 | `Enum.TryParse` 容错，解析失败置 `KeyCode.None` |
| JValue 包装类型 | `SetValue` 用 `Convert.ToBoolean/ToSingle/ToString` 转换，兼容 JSON.NET 的 `JValue` |
| 目录不存在 | `Save` 前自动 `Directory.CreateDirectory` |

## 序列化契约（ISetting）

设置项的持久化由两个虚方法契约定义，自定义设置项需保证取值/恢复对称：

```csharp
object GetValue();   // 返回 bool / float / string（可序列化类型）
void SetValue(object value);  // 从反序列化值恢复；接收的可能是 JValue / long / double 等包装类型
```

内置实现的序列化形式：

| 设置项 | GetValue 返回 | SetValue 转换 |
|---|---|---|
| `BoolSetting` | `bool` | `Convert.ToBoolean` |
| `NumberSetting` | `float` | `Convert.ToSingle` |
| `KeybindSetting` | `KeyCode.ToString()` | `Enum.TryParse(text, true)`，失败置 `None` |

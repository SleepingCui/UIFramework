using System;
using System.Collections.Generic;
using UnityEngine;
using UIFramework.Settings;

namespace UIFramework.Models
{
    /// <summary>
    /// 一个功能模块：开关状态 + 一组设置项 + 弹出子窗口 + 全局开关热键（BindKeySetting）。
    /// 支持 fluent 链式注册设置项与回调：
    /// </summary>
    public class UiModule
    {
        public string Name { get; private set; }
        public string Description { get; private set; }

        /// <summary>右键打开的子窗口是否显示。</summary>
        public bool IsWindowOpen;
        public int SubWindowID;
        public Rect SubWindowRect;

        /// <summary>模块内的全部设置项（含自动添加的 "Bind" 按键设置）。</summary>
        public readonly List<ISetting> Settings = new List<ISetting>();

        /// <summary>模块全局开关热键（自动创建、自动加入 Settings）。</summary>
        public KeybindSetting BindKeySetting;

        /// <summary>模块内任一设置变更或开关切换时触发。</summary>
        public event Action<UiModule> Changed;

        /// <summary>模块开关状态变化时触发。</summary>
        public event Action<UiModule> EnabledChanged;

        private bool _enabled;

        public bool Enabled
        {
            get { return _enabled; }
            set
            {
                if (_enabled == value) return;
                _enabled = value;
                if (EnabledChanged != null) EnabledChanged(this);
                if (Changed != null) Changed(this);
            }
        }

        public UiModule(string name, string desc = "", bool enabled = false)
        {
            Name = name;
            Description = desc;
            Enabled = enabled;
            SubWindowRect = new Rect(0, 0, 240, 0);

            BindKeySetting = new KeybindSetting("Bind");
            AddSetting(BindKeySetting);
            
            Changed += OnModuleChanged;
        }

        private void OnModuleChanged(UiModule module)
        {
            UiFramework.RequestSave();
        }

        /// <summary>添加一个自定义设置项并返回它本身。</summary>
        public T AddSetting<T>(T setting) where T : ISetting
        {
            Settings.Add(setting);
            setting.Changed += OnSettingChanged;
            return setting;
        }

        private void OnSettingChanged(ISetting setting)
        {
            if (Changed != null) Changed(this);
        }

        // ===== Fluent 注册 API =====

        public UiModule Bool(string name, bool defaultValue = false)
        {
            AddSetting(new BoolSetting(name, defaultValue));
            return this;
        }

        public UiModule Number(string name, float defaultValue, float min, float max)
        {
            AddSetting(new NumberSetting(name, defaultValue, min, max));
            return this;
        }

        public UiModule Keybind(string name, KeyCode defaultKey = KeyCode.None)
        {
            AddSetting(new KeybindSetting(name, defaultKey));
            return this;
        }

        /// <summary>订阅模块级变更回调（设置变更 / 开关切换），返回自身以继续链式调用。</summary>
        public UiModule OnChanged(Action<UiModule> callback)
        {
            Changed += callback;
            return this;
        }

        /// <summary>订阅开关状态变化回调，返回自身以继续链式调用。</summary>
        public UiModule OnEnabledChanged(Action<UiModule> callback)
        {
            EnabledChanged += callback;
            return this;
        }

        // ===== 按名取值 API =====

        public bool GetBool(string name)
        {
            BoolSetting s = Find<BoolSetting>(name);
            return s != null ? s.Value : false;
        }

        public float GetNumber(string name)
        {
            NumberSetting s = Find<NumberSetting>(name);
            return s != null ? s.Value : 0f;
        }

        public KeyCode GetKey(string name)
        {
            KeybindSetting s = Find<KeybindSetting>(name);
            return s != null ? s.Key : KeyCode.None;
        }

        public T Find<T>(string name) where T : ISetting
        {
            for (int i = 0; i < Settings.Count; i++)
            {
                ISetting setting = Settings[i];
                if (setting.Name == name && setting is T) return (T)setting;
            }
            return default(T);
        }
    }
}

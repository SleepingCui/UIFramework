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
    public class UIModule
    {
        public string Id { get; private set; }

        public string Name { get; private set; }
        public string Description { get; private set; }

        /// 右键打开的子窗口是否显示
        public bool IsWindowOpen;
        public int SubWindowID;
        public Rect SubWindowRect;
        
        
        public readonly List<ISetting> Settings = new List<ISetting>();
        public KeybindSetting BindKeySetting;
        public event Action<UIModule> Changed;
        public event Action<UIModule> EnabledChanged;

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

        public UIModule(string id, string name, string desc = "", bool enabled = false)
        {
            Id = id;
            Name = name;
            Description = desc;
            Enabled = enabled;
            SubWindowRect = new Rect(0, 0, 240, 0);

            UIManager.RegisterId(id);
            BindKeySetting = new KeybindSetting(id + "::bind", "Bind");
            AddSetting(BindKeySetting);

            Changed += OnModuleChanged;
        }

        private void OnModuleChanged(UIModule module)
        {
            UIManager.RequestSave();
        }

        // 添加一个自定义设置项并返回它本身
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

        // Fluent注册API 

        public UIModule Bool(string id, string name, bool defaultValue = false)
        {
            AddSetting(new BoolSetting(id, name, defaultValue));
            return this;
        }

        public UIModule Number(string id, string name, float defaultValue, float min, float max)
        {
            AddSetting(new NumberSetting(id, name, defaultValue, min, max));
            return this;
        }

        public UIModule Keybind(string id, string name, KeyCode defaultKey = KeyCode.None)
        {
            AddSetting(new KeybindSetting(id, name, defaultKey));
            return this;
        }

        public UIModule Dropdown(string id, string name, string[] options, int defaultIndex = 0)
        {
            AddSetting(new DropdownSetting(id, name, options, defaultIndex));
            return this;
        }

        public UIModule Segmented(string id, string name, string[] options, int defaultIndex = 0)
        {
            AddSetting(new SegmentedSetting(id, name, options, defaultIndex));
            return this;
        }
        
        public UIModule OnChanged(Action<UIModule> callback)
        {
            Changed += callback;
            return this;
        }
        
        public UIModule OnEnabledChanged(Action<UIModule> callback)
        {
            EnabledChanged += callback;
            return this;
        }
        

        public bool GetBool(string id)
        {
            BoolSetting s = Find<BoolSetting>(id);
            return s != null ? s.Value : false;
        }

        public float GetNumber(string id)
        {
            NumberSetting s = Find<NumberSetting>(id);
            return s != null ? s.Value : 0f;
        }

        public KeyCode GetKey(string id)
        {
            KeybindSetting s = Find<KeybindSetting>(id);
            return s != null ? s.Key : KeyCode.None;
        }
        
        public UIModule ColorPicker(string id, string name, Color defaultColor, bool showAlpha = false)
        {
            AddSetting(new ColorPickerSetting(id, name, defaultColor, showAlpha));
            return this;
        }
        
        public Color GetColor(string id)
        {
            ColorPickerSetting s = Find<ColorPickerSetting>(id);
            return s != null ? s.Value : Color.white;
        }
        
        public int GetIndex(string id)
        {
            OptionsSettingBase s = Find<OptionsSettingBase>(id);
            return s != null ? s.Value : 0;
        }

        public T Find<T>(string id) where T : ISetting
        {
            for (int i = 0; i < Settings.Count; i++)
            {
                ISetting setting = Settings[i];
                if (setting.Id == id && setting is T) return (T)setting;
            }
            return default(T);
        }
    }
}

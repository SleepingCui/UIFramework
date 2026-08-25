using System;
using UnityEngine;

namespace UIFramework.Settings
{
    /// <summary>布尔开关设置项</summary>
    public class BoolSetting : SettingBase
    {
        private bool _value;
        private readonly bool _defaultValue;

        /// <summary>当前值；任何变更都会触发 <see cref="SettingBase.Changed"/>。</summary>
        public bool Value
        {
            get { return _value; }
            set
            {
                if (_value == value) return;
                _value = value;
                RaiseChanged();
            }
        }

        public BoolSetting(string id, string name, bool defaultValue = false) : base(id, name)
        {
            _defaultValue = defaultValue;
            _value = defaultValue;
        }

        public override void Reset()
        {
            Value = _defaultValue;
        }

        public override void DrawUI(UIStyles styles)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(Name, styles.LabelStyle);
            GUILayout.FlexibleSpace();

            GUIStyle checkboxStyle = Value ? styles.CheckboxOnStyle : styles.CheckboxOffStyle;
            if (GUILayout.Button("", checkboxStyle, GUILayout.Width(16), GUILayout.Height(16)))
            {
                Value = !Value;
            }
            GUILayout.EndHorizontal();
        }

        public override object GetValue()
        {
            return Value;
        }

        public override void SetValue(object newValue)
        {
            Value = Convert.ToBoolean(newValue);
        }
    }
}

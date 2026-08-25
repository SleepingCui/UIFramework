using System;
using UnityEngine;

namespace UIFramework.Settings
{
    /// <summary>
    /// 数值设置项：文本输入框 + 滑块 + 重置按钮，值会被限制在 [Min, Max]。
    /// 输入框按整数显示（Mathf.RoundToInt），滑块拖拽时逐帧更新。
    /// </summary>
    public class NumberSetting : SettingBase
    {
        private float _value;
        private readonly float _defaultValue;

        public float Min { get; }
        public float Max { get; }

        /// <summary>当前值；任何变更都会触发 <see cref="SettingBase.Changed"/>。</summary>
        public float Value
        {
            get { return _value; }
            set
            {
                value = Mathf.Clamp(value, Min, Max);
                if (Mathf.Approximately(_value, value)) return;
                _value = value;
                RaiseChanged();
            }
        }

        public NumberSetting(string id, string name, float defaultValue, float min, float max) : base(id, name)
        {
            Min = min;
            Max = max;
            _defaultValue = defaultValue;
            _value = Mathf.Clamp(defaultValue, min, max);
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

            string strVal = GUILayout.TextField(Mathf.RoundToInt(Value).ToString(), styles.TextInputStyle, GUILayout.Width(32), GUILayout.Height(18));
            if (float.TryParse(strVal, out float parsed)) Value = parsed;

            GUILayout.Space(2); 

            Value = GUILayout.HorizontalSlider(Value, Min, Max, GUILayout.Width(60));

            GUILayout.Space(4); 

            if (GUILayout.Button("R", styles.ResetBtnStyle, GUILayout.Width(18), GUILayout.Height(18)))
            {
                Reset();
            }

            GUILayout.EndHorizontal();
        }

        public override object GetValue()
        {
            return Value;
        }

        public override void SetValue(object newValue)
        {
            Value = Convert.ToSingle(newValue);
        }
    }
}

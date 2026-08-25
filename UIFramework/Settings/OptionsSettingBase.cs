using System;
using UnityEngine;

namespace UIFramework.Settings
{
    /// <summary>
    /// 选项型设置项公共基类
    /// </summary>
    public abstract class OptionsSettingBase : SettingBase
    {
        /// <summary>选项文本列表</summary>
        protected string[] Options { get; private set; }

        private int _value;
        private readonly int _defaultIndex;

        /// <summary>当前选中的选项索引（0 基）；任何变更都会触发 <see cref="SettingBase.Changed"/></summary>
        public int Value
        {
            get { return _value; }
            set
            {
                if (Options.Length == 0) return;
                int clamped = Mathf.Clamp(value, 0, Options.Length - 1);
                if (_value == clamped) return;
                _value = clamped;
                RaiseChanged();
            }
        }

        /// <summary>当前选中项的文本；选项为空时返回空串</summary>
        public string SelectedText
        {
            get { return Options.Length > 0 ? Options[_value] : ""; }
        }

        protected OptionsSettingBase(string id, string name, string[] options, int defaultIndex) : base(id, name)
        {
            Options = options ?? new string[0];
            _defaultIndex = ClampIndex(defaultIndex);
            _value = _defaultIndex;
        }

        private int ClampIndex(int index)
        {
            return Options.Length == 0 ? 0 : Mathf.Clamp(index, 0, Options.Length - 1);
        }

        public override void Reset()
        {
            Value = _defaultIndex;
        }

        public override object GetValue()
        {
            return Value;
        }

        /// <summary>恢复值：容错转换（JSON 里的整数是 long/Int64），畸形值回退默认索引</summary>
        public override void SetValue(object newValue)
        {
            if (newValue == null) return;

            try
            {
                // 兼容 long、double、string 等各种 JSON 转换出来的数值类型
                int parsedValue = Convert.ToInt32(newValue);
                Value = parsedValue;
            }
            catch
            {
                Value = 0;
            }
        }
    }
}

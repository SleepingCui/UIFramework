using System;
using UnityEngine;

namespace UIFramework.Settings
{
    /// <summary>
    /// 按键绑定设置项：点击 [F8] 按钮进入绑定模式，按下任意键完成绑定，Esc 取消（设为 None）。
    /// 仅 <see cref="UIFramework.Models.UiModule.BindKeySetting"/> 会被当作模块的全局开关热键处理，其余按键设置只做被动存储。
    /// </summary>
    public class KeybindSetting : SettingBase
    {
        private KeyCode _key;
        private readonly KeyCode _defaultKey;

        /// <summary>当前绑定的按键；任何变更都会触发 <see cref="SettingBase.Changed"/>。</summary>
        public KeyCode Key
        {
            get { return _key; }
            set
            {
                if (_key == value) return;
                _key = value;
                RaiseChanged();
            }
        }

        /// <summary>是否正处于等待按键的绑定捕获状态</summary>
        public bool IsBinding { get; set; }

        public KeybindSetting(string name, KeyCode defaultKey = KeyCode.None) : base(name)
        {
            _defaultKey = defaultKey;
            _key = defaultKey;
        }

        public override void Reset()
        {
            Key = _defaultKey;
            IsBinding = false;
        }

        public override void DrawUI(UiStyles styles)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(Name, styles.LabelStyle);
            GUILayout.FlexibleSpace();

            string bindBtnText = IsBinding ? "[...]" : (Key == KeyCode.None ? "None" : Key.ToString());
            if (GUILayout.Button(bindBtnText, styles.BindBtnStyle, GUILayout.Width(60), GUILayout.Height(18)))
            {
                IsBinding = true;
            }

            GUILayout.Space(4);

            if (GUILayout.Button("R", styles.ResetBtnStyle, GUILayout.Width(18), GUILayout.Height(18)))
            {
                Reset();
            }
            GUILayout.EndHorizontal();
        }

        public override object GetValue()
        {
            return Key.ToString();
        }

        public override void SetValue(object newValue)
        {
            string text = newValue == null ? "" : newValue.ToString();
            Key = Enum.TryParse(text, true, out KeyCode parsed) ? parsed : KeyCode.None;
        }
    }
}

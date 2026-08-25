using UnityEngine;

namespace UIFramework.Settings
{
    /// <summary>
    /// 分段控制器设置项
    /// </summary>
    public class SegmentedSetting : OptionsSettingBase
    {
        //单段按钮高度
        private const float SegmentHeight = 20f;

        private Vector2 _segScroll;

        public SegmentedSetting(string id, string name, string[] options, int defaultIndex = 0) : base(id, name, options, defaultIndex) { }

        public override void DrawUI(UIStyles styles)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(Name, styles.LabelStyle);
            GUILayout.Space(6);

            // 预留横向滚动条高度
            float barHeight = Mathf.Max(10f, GUI.skin.horizontalScrollbar.fixedHeight); 
            _segScroll = GUILayout.BeginScrollView(_segScroll, GUI.skin.horizontalScrollbar, GUIStyle.none, GUILayout.ExpandWidth(true), GUILayout.Height(SegmentHeight + barHeight));

            GUILayout.BeginHorizontal();
            for (int i = 0; i < Options.Length; i++)
            {
                GUIStyle segmentStyle = (i == Value) ? styles.SegmentOnStyle : styles.SegmentOffStyle;
                if (GUILayout.Button(Options[i], segmentStyle, GUILayout.Height(SegmentHeight)))
                {
                    Value = i;
                }
            }
            GUILayout.EndHorizontal();

            GUILayout.EndScrollView();
            GUILayout.EndHorizontal();
        }
    }
}

using UnityEngine;

namespace UIFramework.Settings
{
    /// <summary>
    /// 下拉菜单设置项
    /// </summary>
    public class DropdownSetting : OptionsSettingBase
    {
        private const float MaxPopupHeight = 160f;
        private const float RowHeight = 22f;
        private const float ArrowWidth = 14f;
        private const float MarqueeSpeed = 40f;

        private bool _popupOpen;
        private Vector2 _popupScroll;
        private Rect _interactiveRect;
        
        public bool PopupOpen { get { return _popupOpen; } }
        public Rect InteractiveRect { get { return _interactiveRect; } }

        public DropdownSetting(string id, string name, string[] options, int defaultIndex = 0) : base(id, name, options, defaultIndex) { }

        public void ClosePopup()
        {
            _popupOpen = false;
        }

        public override void DrawUI(UIStyles styles)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(Name, styles.LabelStyle);
            GUILayout.Space(6);
            
            bool clicked = GUILayout.Button("", styles.DropdownBtnStyle, GUILayout.ExpandWidth(true), GUILayout.Height(RowHeight));
            Rect btnRect = GUILayoutUtility.GetLastRect();

            if (clicked && Options.Length > 0)
            {
                if (_popupOpen)
                {
                    _popupOpen = false;
                }
                else
                {
                    _popupOpen = true;
                    _popupScroll = Vector2.zero;
                }
            }
            GUILayout.EndHorizontal();

            // 内联展开的选项列表
            Rect popupRect = new Rect(0, 0, 0, 0);
            if (_popupOpen)
            {
                GUILayout.Space(2);
                float listHeight = Mathf.Min(Options.Length * RowHeight, MaxPopupHeight);
                _popupScroll = GUILayout.BeginScrollView(_popupScroll, GUILayout.ExpandWidth(true), GUILayout.Height(listHeight));
                for (int i = 0; i < Options.Length; i++)
                {
                    GUIStyle optionStyle = (i == Value) ? styles.PopupSelectedStyle : styles.PopupOptionStyle;
                    if (GUILayout.Button(Options[i], optionStyle, GUILayout.Height(RowHeight), GUILayout.ExpandWidth(true)))
                    {
                        Value = i;
                        _popupOpen = false;
                    }
                }
                GUILayout.EndScrollView();
                popupRect = GUILayoutUtility.GetLastRect();
            }

            _interactiveRect = Union(btnRect, popupRect);

            if (Event.current.type == EventType.Repaint)
            {
                DrawButtonFace(btnRect, styles);
            }
        }

        private void DrawButtonFace(Rect btnRect, UIStyles styles)
        {
            GUIContent arrow = new GUIContent("▾");
            Vector2 arrowSize = styles.DropdownBtnStyle.CalcSize(arrow);
            float arrowX = btnRect.xMax - ArrowWidth + (ArrowWidth - arrowSize.x) * 0.5f;
            GUI.Label(new Rect(arrowX, btnRect.y, arrowSize.x, btnRect.height), arrow, styles.DropdownBtnStyle);

            // 左侧当前值文本
            Rect textRect = new Rect(btnRect.x + 4f, btnRect.y, btnRect.width - 4f - ArrowWidth, btnRect.height);
            DrawMarqueeOrLabel(textRect, SelectedText, styles.DropdownBtnStyle);
        }

        /// <summary>在给定矩形内绘制文本；文本超宽时无缝循环滚动（跑马灯）仅在 Repaint 调用。</summary>
        private void DrawMarqueeOrLabel(Rect textRect, string text, GUIStyle style)
        {
            GUIContent content = new GUIContent(text);
            Vector2 textSize = style.CalcSize(content);
            if (textSize.x <= textRect.width)
            {
                GUI.Label(textRect, content, style);
                return;
            }

            GUI.BeginGroup(textRect);
            float offset = (Time.unscaledTime * MarqueeSpeed) % textSize.x;
            float x1 = textRect.width - offset;
            GUI.Label(new Rect(x1, 0, textSize.x, textRect.height), content, style);
            GUI.Label(new Rect(x1 + textSize.x, 0, textSize.x, textRect.height), content, style);
            GUI.EndGroup();
        }

        private static Rect Union(Rect a, Rect b)
        {
            if (b.width <= 0f || b.height <= 0f) return a;
            float xMin = Mathf.Min(a.xMin, b.xMin);
            float yMin = Mathf.Min(a.yMin, b.yMin);
            float xMax = Mathf.Max(a.xMax, b.xMax);
            float yMax = Mathf.Max(a.yMax, b.yMax);
            return Rect.MinMaxRect(xMin, yMin, xMax, yMax);
        }
    }
}

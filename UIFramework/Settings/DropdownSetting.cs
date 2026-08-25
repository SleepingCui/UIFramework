using UnityEngine;

namespace UIFramework.Settings
{
    public class DropdownSetting : OptionsSettingBase
    {
        private bool _popupOpen;
        private Vector2 _popupScroll;
        private Rect _buttonRect;
        private Rect _interactiveRect;
        
        private const float MarqueeSpeed = 35f; 
        private const float MarqueePause = 1.0f; 

        public Rect InteractiveRect => _interactiveRect;
        public bool PopupOpen => _popupOpen;

        public DropdownSetting(string id, string name, string[] options, int defaultIndex = 0)
            : base(id, name, options, defaultIndex)
        {
        }

        public void ClosePopup()
        {
            _popupOpen = false;
        }

        public override void DrawUI(UIStyles styles)
        {
            GUILayout.BeginHorizontal();
            
            GUILayout.Label(Name, styles.LabelStyle);
            GUILayout.Space(6);
            
            string currentText = (Value >= 0 && Value < Options.Length) ? Options[Value] : "";
            Rect btnRect = GUILayoutUtility.GetRect(GUIContent.none, styles.DropdownBtnStyle, GUILayout.ExpandWidth(true), GUILayout.Height(20));
            
            if (GUI.Button(btnRect, GUIContent.none, styles.DropdownBtnStyle))
            {
                _popupOpen = !_popupOpen;
                _popupScroll = Vector2.zero;
            }
            
            if (Event.current.type == EventType.Repaint)
            {
                _buttonRect = btnRect;

                float arrowWidth = 14f;
                Rect textClipRect = new Rect(btnRect.x + 6, btnRect.y, btnRect.width - arrowWidth - 8, btnRect.height);
                Rect arrowRect = new Rect(btnRect.xMax - arrowWidth, btnRect.y, arrowWidth, btnRect.height);
                styles.DropdownBtnStyle.Draw(arrowRect, new GUIContent(_popupOpen ? "▲" : "▼"), false, false, false, false);
                
                Vector2 textSize = styles.DropdownBtnStyle.CalcSize(new GUIContent(currentText));
                
                if (textSize.x > textClipRect.width)
                {
                    float overflow = textSize.x - textClipRect.width;
                    float totalCycleTime = (overflow / MarqueeSpeed) + (MarqueePause * 2);
                    float timer = Time.unscaledTime % totalCycleTime;

                    float offsetX = 0f;
                    if (timer > MarqueePause && timer < MarqueePause + (overflow / MarqueeSpeed))
                    {
                        offsetX = (timer - MarqueePause) * MarqueeSpeed;
                    }
                    else if (timer >= MarqueePause + (overflow / MarqueeSpeed))
                    {
                        offsetX = overflow;
                    }
                    GUI.BeginGroup(textClipRect);
                    GUI.Label(new Rect(-offsetX, 0, textSize.x, textClipRect.height), currentText, styles.DropdownBtnStyle);
                    GUI.EndGroup();
                }
                else
                {
                    GUI.Label(textClipRect, currentText, styles.DropdownBtnStyle);
                }
            }

            GUILayout.EndHorizontal();
        }

        public void DrawPopupOverlay(UIStyles styles)
        {
            if (!_popupOpen || Options == null || Options.Length == 0) return;

            float itemHeight = 20f;
            float maxVisibleItems = 5f;
            float totalHeight = Mathf.Min(Options.Length * itemHeight, itemHeight * maxVisibleItems);

            Rect popupRect = new Rect(_buttonRect.x, _buttonRect.yMax + 2, _buttonRect.width, totalHeight);
            _interactiveRect = Union(_buttonRect, popupRect);
            GUI.Box(popupRect, GUIContent.none, styles.BindBtnStyle);
            GUILayout.BeginArea(popupRect);
            _popupScroll = GUILayout.BeginScrollView(_popupScroll, false, false, GUILayout.Width(popupRect.width), GUILayout.Height(popupRect.height));

            for (int i = 0; i < Options.Length; i++)
            {
                GUIStyle itemStyle = (i == Value) ? styles.PopupSelectedStyle : styles.PopupOptionStyle;

                if (GUILayout.Button(Options[i], itemStyle, GUILayout.Height(itemHeight), GUILayout.ExpandWidth(true)))
                {
                    Value = i;
                    _popupOpen = false;
                    UIManager.RequestSave();
                    Event.current.Use();
                }
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private static Rect Union(Rect r1, Rect r2)
        {
            if (r2.width <= 0 || r2.height <= 0) return r1;
            float xMin = Mathf.Min(r1.xMin, r2.xMin);
            float yMin = Mathf.Min(r1.yMin, r2.yMin);
            float xMax = Mathf.Max(r1.xMax, r2.xMax);
            float yMax = Mathf.Max(r1.yMax, r2.yMax);
            return new Rect(xMin, yMin, xMax - xMin, yMax - yMin);
        }
        
        public float GetExtraPopupHeight()
        {
            if (!_popupOpen || Options == null || Options.Length == 0) return 0f;
            float itemHeight = 20f;
            float maxVisibleItems = 5f;
            return Mathf.Min(Options.Length * itemHeight, itemHeight * maxVisibleItems) + 4f;
        }
    }
}
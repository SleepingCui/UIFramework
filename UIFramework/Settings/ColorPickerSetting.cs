using System;
using UnityEngine;

namespace UIFramework.Settings
{
    /// <summary>
    /// 颜色选择器设置项
    /// </summary>
    public class ColorPickerSetting : SettingBase
    {
        private Color _value;
        private readonly Color _defaultValue;
        private Texture2D _previewTex;
        private bool _isOpen;

        public bool ShowAlpha { get; }
        public bool IsOpen => _isOpen;

        public Color Value
        {
            get => _value;
            set
            {
                if (_value == value) return;
                _value = value;
                UpdatePreviewTexture();
                RaiseChanged();
            }
        }

        public ColorPickerSetting(string id, string name, Color defaultColor, bool showAlpha = false) 
            : base(id, name)
        {
            ShowAlpha = showAlpha;
            _defaultValue = defaultColor;
            _value = defaultColor;
            UpdatePreviewTexture();
        }

        private void UpdatePreviewTexture()
        {
            int width = 32;
            int height = 18;
            int padding = 2; 
            Color borderColor = new Color(0.05f, 0.05f, 0.05f, 1.0f); 

            if (_previewTex == null || _previewTex.width != width || _previewTex.height != height)
            {
                _previewTex = new Texture2D(width, height, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Clamp
                };
            }

            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    bool isInner = x >= padding && x < width - padding && y >= padding && y < height - padding;
                    pixels[y * width + x] = isInner ? _value : borderColor;
                }
            }

            _previewTex.SetPixels(pixels);
            _previewTex.Apply();
        }
        
        

        public override void Reset()
        {
            Value = _defaultValue;
            _isOpen = false;
        }

        public override void DrawUI(UIStyles styles)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(Name, styles.LabelStyle);
            GUILayout.FlexibleSpace();
            
            GUIContent previewContent = new GUIContent(_previewTex);
            if (GUILayout.Button(previewContent, styles.BindBtnStyle, GUILayout.Width(32), GUILayout.Height(18)))
            {
                _isOpen = !_isOpen;
            }

            GUILayout.Space(4);

            if (GUILayout.Button("R", styles.ResetBtnStyle, GUILayout.Width(18), GUILayout.Height(18)))
            {
                Reset();
            }
            GUILayout.EndHorizontal();
            
            if (_isOpen)
            {
                GUILayout.Space(2);
                DrawChannelSlider("R", ref _value.r, styles);
                DrawChannelSlider("G", ref _value.g, styles);
                DrawChannelSlider("B", ref _value.b, styles);
                if (ShowAlpha)
                {
                    DrawChannelSlider("A", ref _value.a, styles);
                }
                UpdatePreviewTexture();
            }
        }

        private void DrawChannelSlider(string label, ref float channelValue, UIStyles styles)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Space(12); 
            GUILayout.Label(label, styles.LabelStyle, GUILayout.Width(12));

            int currentInt = Mathf.RoundToInt(channelValue * 255f);
            string strVal = GUILayout.TextField(currentInt.ToString(), styles.TextInputStyle, GUILayout.Width(32), GUILayout.Height(16));
            if (int.TryParse(strVal, out int parsedInt))
            {
                parsedInt = Mathf.Clamp(parsedInt, 0, 255);
                float newChan = parsedInt / 255f;
                if (!Mathf.Approximately(channelValue, newChan))
                {
                    channelValue = newChan;
                    RaiseChanged();
                }
            }

            GUILayout.Space(2);
            float newSliderVal = GUILayout.HorizontalSlider(channelValue, 0f, 1f, GUILayout.ExpandWidth(true));
            if (!Mathf.Approximately(channelValue, newSliderVal))
            {
                channelValue = newSliderVal;
                RaiseChanged();
            }

            GUILayout.EndHorizontal();
        }

        public override object GetValue()
        {
            return ShowAlpha 
                ? "#" + ColorUtility.ToHtmlStringRGBA(Value) 
                : "#" + ColorUtility.ToHtmlStringRGB(Value);
        }

        public override void SetValue(object newValue)
        {
            if (newValue != null && ColorUtility.TryParseHtmlString(newValue.ToString(), out Color parsedColor))
            {
                Value = parsedColor;
            }
            else
            {
                Value = _defaultValue;
            }
        }
    }
}
using UnityEngine;

namespace UIFramework
{
    /// <summary>
    /// 框架内置的深色主题样式集：圆角窗口、模块按钮、复选框、输入框等。
    /// 所有纹理均通过 TextureFactory 运行时生成；调用 Rebuild() 可整体重建。
    /// </summary>
    public class UIStyles
    {
        public GUIStyle WindowStyle, SubWindowStyle, HeaderStyle, ModuleOffStyle, ModuleOnStyle;
        public GUIStyle LabelStyle, DescriptionStyle, BindBtnStyle, ResetBtnStyle, TextInputStyle;
        public GUIStyle CheckboxOffStyle, CheckboxOnStyle;
        public GUIStyle DropdownBtnStyle, SegmentOffStyle, SegmentOnStyle, PopupOptionStyle, PopupSelectedStyle;

        private Texture2D _windowBgTex, _moduleOffTex, _moduleOnTex, _darkInputTex, _checkboxOnTex, _hoverTex;

        public void Init()
        {
            Color windowBgColor = new Color(0f, 0f, 0f, 102f / 255f);
            Color borderColor = new Color(76f / 255f, 76f / 255f, 76f / 255f, 76f / 255f);

            Color modOffBg = new Color(0.18f, 0.18f, 0.20f, 1.0f);
            Color modOnBg = new Color(0.55f, 0.20f, 0.90f, 1.0f);
            Color darkInputColor = new Color(0.05f, 0.05f, 0.05f, 1.0f);

            int windowRadius = 8;
            _windowBgTex = TextureFactory.CreateRounded(64, 64, windowRadius, windowBgColor, borderColor, 1);

            int btnRadius = 1;
            _moduleOffTex = TextureFactory.CreateRounded(64, 24, btnRadius, modOffBg);
            _moduleOnTex = TextureFactory.CreateRounded(64, 24, btnRadius, modOnBg);
            _darkInputTex = TextureFactory.CreateSolid(darkInputColor);
            _hoverTex = TextureFactory.CreateSolid(new Color(0.28f, 0.28f, 0.30f, 1f));

            WindowStyle = new GUIStyle
            {
                normal = { background = _windowBgTex },
                padding = new RectOffset(8, 8, 8, 8),
                border = new RectOffset(windowRadius, windowRadius, windowRadius, windowRadius)
            };

            SubWindowStyle = new GUIStyle
            {
                normal = { background = _windowBgTex },
                padding = new RectOffset(8, 8, 8, 8),
                border = new RectOffset(windowRadius, windowRadius, windowRadius, windowRadius)
            };

            HeaderStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.white }
            };

            ModuleOffStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                wordWrap = false, 
                border = new RectOffset(btnRadius, btnRadius, btnRadius, btnRadius)
            };
            
            SetSolidStyle(ModuleOffStyle, _moduleOffTex, new Color(0.85f, 0.85f, 0.85f), 12, TextAnchor.MiddleLeft);
            ModuleOnStyle = new GUIStyle(ModuleOffStyle);
            SetSolidStyle(ModuleOnStyle, _moduleOnTex, Color.white, 12, TextAnchor.MiddleLeft);

            LabelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                wordWrap = false,
                alignment = TextAnchor.MiddleLeft,
                normal = { textColor = new Color(0.85f, 0.85f, 0.85f) }
            };

            DescriptionStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 10,
                alignment = TextAnchor.MiddleLeft,
                wordWrap = true,
                normal = { textColor = new Color(0.6f, 0.6f, 0.6f) }
            };

            // 绑定按钮样式
            BindBtnStyle = new GUIStyle(GUI.skin.button);
            SetSolidStyle(BindBtnStyle, _darkInputTex, Color.white, 11);

            // 重置与关闭按钮样式
            ResetBtnStyle = new GUIStyle(GUI.skin.button);
            SetSolidStyle(ResetBtnStyle, _darkInputTex, new Color(0.85f, 0.85f, 0.85f), 10);

            // Checkbox 复选框样式（未选中/选中）
            CheckboxOffStyle = new GUIStyle(GUI.skin.button);
            SetSolidStyle(CheckboxOffStyle, _darkInputTex, Color.clear, 10);

            // 创建 16x16 大小，外框黑色，中间白色，四周留白 3 像素的嵌套纹理
            _checkboxOnTex = TextureFactory.CreateBordered(16, darkInputColor, Color.white, 3);

            CheckboxOnStyle = new GUIStyle(GUI.skin.button);
            SetSolidStyle(CheckboxOnStyle, _checkboxOnTex, Color.clear, 10);

            TextInputStyle = new GUIStyle(GUI.skin.textField)
            {
                fontSize = 11,
                alignment = TextAnchor.MiddleCenter
            };
            TextInputStyle.normal.background = _darkInputTex;
            TextInputStyle.normal.textColor = Color.white;
            TextInputStyle.hover.background = _darkInputTex;
            TextInputStyle.hover.textColor = Color.white;
            TextInputStyle.active.background = _darkInputTex;
            TextInputStyle.active.textColor = Color.white;

            // 下拉按钮：深色实底、白字、左对齐；文字由 DropdownSetting 手动绘制（跑马灯 + 右缘箭头）
            DropdownBtnStyle = new GUIStyle(GUI.skin.button);
            SetSolidStyle(DropdownBtnStyle, _darkInputTex, Color.white, 11, TextAnchor.MiddleLeft);
            DropdownBtnStyle.wordWrap = false;

            // 分段控制器段按钮：未选中 / 选中（左侧 2px 缝隙分隔相邻段，两样式 margin 一致防高度不齐）
            SegmentOffStyle = new GUIStyle(GUI.skin.button);
            SetSolidStyle(SegmentOffStyle, _moduleOffTex, new Color(0.85f, 0.85f, 0.85f), 10, TextAnchor.MiddleCenter);
            SegmentOffStyle.margin = new RectOffset(2, 0, 2, 2);

            SegmentOnStyle = new GUIStyle(GUI.skin.button);
            SetSolidStyle(SegmentOnStyle, _moduleOnTex, Color.white, 10, TextAnchor.MiddleCenter);
            SegmentOnStyle.margin = new RectOffset(2, 0, 2, 2);

            // 下拉弹层选项：普通 / 悬停高亮 / 选中
            PopupOptionStyle = new GUIStyle(GUI.skin.button);
            SetSolidStyle(PopupOptionStyle, _darkInputTex, new Color(0.9f, 0.9f, 0.9f), 11, TextAnchor.MiddleLeft);
            PopupOptionStyle.hover.background = _hoverTex;
            PopupOptionStyle.hover.textColor = Color.white;

            PopupSelectedStyle = new GUIStyle(GUI.skin.button);
            SetSolidStyle(PopupSelectedStyle, _moduleOnTex, Color.white, 11, TextAnchor.MiddleLeft);
        }

        /// <summary>释放当前纹理并重新生成全部样式（可用于换肤后整体刷新）</summary>
        public void Rebuild()
        {
            DestroyTextures();
            Init();
        }

        public void DestroyTextures()
        {
            DestroyTexture(_windowBgTex); _windowBgTex = null;
            DestroyTexture(_moduleOffTex); _moduleOffTex = null;
            DestroyTexture(_moduleOnTex); _moduleOnTex = null;
            DestroyTexture(_darkInputTex); _darkInputTex = null;
            DestroyTexture(_checkboxOnTex); _checkboxOnTex = null;
            DestroyTexture(_hoverTex); _hoverTex = null;
        }

        private static void DestroyTexture(Texture2D tex)
        {
            if (tex == null) return;
            if (Application.isPlaying) Object.Destroy(tex);
            else Object.DestroyImmediate(tex);
        }

        private void SetSolidStyle(GUIStyle style, Texture2D bgTex, Color textColor, int fontSize, TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            style.fontSize = fontSize;
            style.alignment = alignment;

            style.margin = new RectOffset(0, 0, 2, 2);
            style.padding = new RectOffset(0, 0, 0, 0);
            style.border = new RectOffset(0, 0, 0, 0);

            style.normal.background = bgTex;
            style.normal.textColor = textColor;
            style.hover.background = bgTex;
            style.hover.textColor = textColor;
            style.active.background = bgTex;
            style.active.textColor = textColor;
            style.onNormal.background = bgTex;
            style.onNormal.textColor = textColor;
            style.onHover.background = bgTex;
            style.onHover.textColor = textColor;
            style.onActive.background = bgTex;
            style.onActive.textColor = textColor;
        }
    }
}

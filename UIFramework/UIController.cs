using UnityEngine;
using UIFramework.Models;
using UIFramework.Settings;

namespace UIFramework
{
    /// <summary>
    /// 框架的 MonoBehaviour 驱动
    /// </summary>
    public class UIController : MonoBehaviour
    {
        private const int MaxPanelContentHeight = 420;
        private const float AutoSaveInterval = 1.0f;
        private const float DotWidth = 14f;
        private const float DotLeftMargin = 4f;

        private readonly UIStyles _styles = new UIStyles();
        private bool _stylesInitialized;
        private float _lastSaveTime;

        private bool _cursorCaptured;
        private bool _prevCursorVisible;
        private CursorLockMode _prevCursorLockMode;

        private void Awake()
        {
            // 为所有面板与模块分配种子化窗口 ID
            foreach (var panel in UIManager.Panels)
            {
                panel.WindowID = UIManager.NextWindowId();
                foreach (var mod in panel.Modules)
                {
                    mod.SubWindowID = UIManager.NextWindowId();
                }
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(UIManager.ToggleKey))
            {
                UIManager.ShowGUI = !UIManager.ShowGUI;
            }

            HandleGlobalBinds();
            HandleCursor();
            AutoSave();
        }

        /// <summary>处理各模块的全局开关热键</summary>
        private void HandleGlobalBinds()
        {
            foreach (var panel in UIManager.Panels)
            {
                foreach (var mod in panel.Modules)
                {
                    var bind = mod.BindKeySetting;
                    if (bind.Key != KeyCode.None && !bind.IsBinding && Input.GetKeyDown(bind.Key))
                    {
                        mod.Enabled = !mod.Enabled;
                    }
                }
            }
        }

        /// <summary>界面显示时强制显示光标并解除锁定，隐藏时恢复原状</summary>
        private void HandleCursor()
        {
            bool show = UIManager.ShowGUI;
            if (show && !_cursorCaptured)
            {
                _cursorCaptured = true;
                _prevCursorVisible = Cursor.visible;
                _prevCursorLockMode = Cursor.lockState;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else if (!show && _cursorCaptured)
            {
                Cursor.visible = _prevCursorVisible;
                Cursor.lockState = _prevCursorLockMode;
                _cursorCaptured = false;
            }
        }

        /// <summary>防抖自动保存：有变更且距上次保存超过间隔时写盘</summary>
        private void AutoSave()
        {
            if (UIManager.HasPendingSave() && Time.unscaledTime - _lastSaveTime >= AutoSaveInterval)
            {
                UIManager.Save();
                _lastSaveTime = Time.unscaledTime;
            }
        }

        private void OnApplicationQuit()
        {
            UIManager.Save();
        }

        private void OnGUI()
        {
            if (!UIManager.ShowGUI) return;

            if (!_stylesInitialized)
            {
                _styles.Init();
                _stylesInitialized = true;
            }

            GUI.depth = -9999;

            Matrix4x4 backupMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(UIManager.UIScale, UIManager.UIScale, 1f));

            HandleKeybindInput();
            HandleDropdownClose();

            // 主面板
            for (int i = 0; i < UIManager.Panels.Count; i++)
            {
                var panel = UIManager.Panels[i];
                Rect before = panel.WindowRect;
                panel.WindowRect = GUILayout.Window(panel.WindowID, panel.WindowRect,
                    (id) => DrawPanelContent(id, panel), "", _styles.WindowStyle);
                if (panel.WindowRect != before)
                {
                    UIManager.RequestSave();
                }
            }

            // 子窗口
            for (int i = 0; i < UIManager.Panels.Count; i++)
            {
                foreach (var mod in UIManager.Panels[i].Modules)
                {
                    if (mod.IsWindowOpen)
                    {
                        mod.SubWindowRect = GUILayout.Window(mod.SubWindowID, mod.SubWindowRect,
                            (id) => DrawSubSettingsWindow(id, mod), "", _styles.SubWindowStyle);
                    }
                }
            }
            
           
            
            GUI.matrix = backupMatrix;
        }

        /// <summary>子窗口内按键绑定捕获</summary>
        private void HandleKeybindInput()
        {
            Event e = Event.current;
            if (e != null && e.isKey && e.type == EventType.KeyDown)
            {
                foreach (var panel in UIManager.Panels)
                {
                    foreach (var mod in panel.Modules)
                    {
                        foreach (var setting in mod.Settings)
                        {
                            KeybindSetting bind = setting as KeybindSetting;
                            if (bind != null && bind.IsBinding)
                            {
                                bind.Key = (e.keyCode == KeyCode.Escape) ? KeyCode.None : e.keyCode;
                                bind.IsBinding = false;
                                e.Use();
                                return;
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 必须在窗口绘制循环之前执行——后续控件（主面板按钮、前面的设置项等）会 Event.Use()，导致在 DrawUI 内检查不到 MouseDown。
        /// 子窗口隐藏时强制复位弹层状态。
        /// </summary>
        private void HandleDropdownClose()
        {
            if (Event.current.type != EventType.MouseDown) return;

            foreach (var panel in UIManager.Panels)
            {
                foreach (var mod in panel.Modules)
                {
                    for (int i = 0; i < mod.Settings.Count; i++)
                    {
                        DropdownSetting setting = mod.Settings[i] as DropdownSetting;
                        if (setting == null) continue;

                        if (!mod.IsWindowOpen)
                        {
                            setting.ClosePopup();
                            continue;
                        }
                        
                        Rect r = setting.InteractiveRect;
                        r.x += mod.SubWindowRect.x;
                        r.y += mod.SubWindowRect.y;
                        if (setting.PopupOpen && !r.Contains(Event.current.mousePosition))
                        {
                            setting.ClosePopup();
                        }
                    }
                }
            }
        }

        // 形参 windowID 由 GUILayout.Window 的委托签名要求，框架内部无需使用
        // ReSharper disable once UnusedParameter.Local
        private void DrawPanelContent(int windowID, UIPanel panel)
        {
            GUILayout.BeginVertical();
            GUILayout.Space(2);
            GUILayout.Label(panel.Title, _styles.HeaderStyle, GUILayout.Height(22));
            GUILayout.Space(4);
            panel.ScrollPos = GUILayout.BeginScrollView(panel.ScrollPos, GUILayout.Height(MaxPanelContentHeight));
            GUILayout.BeginVertical(GUILayout.ExpandWidth(true));
            for (int i = 0; i < panel.Modules.Count; i++)
            {
                var mod = panel.Modules[i];
                GUIStyle btnStyle = mod.Enabled ? _styles.ModuleOnStyle : _styles.ModuleOffStyle;
                Rect btnRect = GUILayoutUtility.GetRect(new GUIContent(mod.Name), btnStyle, GUILayout.Height(24));
                Event e = Event.current;

                if (e.type == EventType.MouseDown && btnRect.Contains(e.mousePosition))
                {
                    if (e.button == 0) mod.Enabled = !mod.Enabled;
                    else if (e.button == 1)
                    {
                        mod.IsWindowOpen = !mod.IsWindowOpen;
                        if (mod.IsWindowOpen)
                        {
                            mod.SubWindowRect.x = panel.WindowRect.x + panel.WindowRect.width + 10;
                            mod.SubWindowRect.y = panel.WindowRect.y;
                        }
                    }
                    e.Use();
                }
                
                if (e.type == EventType.Repaint)
                {
                    btnStyle.Draw(btnRect, false, false, false, false);
                    if (mod.IsWindowOpen)
                    {
                        GUI.Label(new Rect(btnRect.x + DotLeftMargin, btnRect.y, DotWidth, btnRect.height), "●", btnStyle);
                    }
                    Vector2 nameSize = btnStyle.CalcSize(new GUIContent(mod.Name));
                    float nameX = btnRect.x + (btnRect.width - nameSize.x) * 0.5f;
                    GUI.Label(new Rect(nameX, btnRect.y, nameSize.x + 2f, btnRect.height), mod.Name, btnStyle);
                }

                GUILayout.Space(2);
            }
            GUILayout.EndVertical();

            GUILayout.EndScrollView();

            GUILayout.EndVertical();
            GUI.DragWindow(new Rect(0, 0, panel.WindowRect.width, 30));
        }
        
        // ReSharper disable once UnusedParameter.Local
        private void DrawSubSettingsWindow(int windowID, UIModule mod)
        {
            GUILayout.BeginVertical();
            GUILayout.Space(2);

            // 标题栏 + X 
            GUILayout.BeginHorizontal();
            GUILayout.Label(mod.Name, _styles.HeaderStyle, GUILayout.Height(20));
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("X", _styles.ResetBtnStyle, GUILayout.Width(18), GUILayout.Height(18)))
            {
                mod.IsWindowOpen = false;
            }
            GUILayout.EndHorizontal();

            // Desc
            if (!string.IsNullOrEmpty(mod.Description))
            {
                GUILayout.Space(2);
                GUILayout.Label(mod.Description, _styles.DescriptionStyle);
            }

            GUILayout.Space(6);

            DropdownSetting activeDropdown = null;
            foreach (var setting in mod.Settings)
            {
                if (setting is DropdownSetting ds && ds.PopupOpen)
                {
                    activeDropdown = ds;
                    break;
                }
            }

            bool wasEnabled = GUI.enabled;
            
            foreach (var setting in mod.Settings)
            {
                if (activeDropdown != null && setting != activeDropdown)
                {
                    if (Event.current.isMouse && activeDropdown.InteractiveRect.Contains(Event.current.mousePosition))
                    {
                        GUI.enabled = false;
                    }
                }

                setting.DrawUI(_styles);
                GUI.enabled = wasEnabled;
                GUILayout.Space(3);
            }
            
            if (activeDropdown != null)
            {
                activeDropdown.DrawPopupOverlay(_styles);
                float extraHeight = activeDropdown.GetExtraPopupHeight();
                if (extraHeight > 0)
                {
                    GUILayout.Space(extraHeight);
                }
            }

            GUILayout.EndVertical();
            GUI.DragWindow(new Rect(0, 0, mod.SubWindowRect.width, 30));
        }
    }
}

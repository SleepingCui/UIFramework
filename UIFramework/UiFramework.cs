using System.Collections.Generic;
using UnityEngine;
using UIFramework.Models;
using UIFramework.Persistence;
using UIFramework.Settings;

namespace UIFramework
{
    /// <summary>
    /// 框架门面（静态入口）：
    /// 面板注册、界面显隐、UI 缩放、全局热键、JSON 持久化。
    /// </summary>
    public static class UiFramework
    {
        // ReSharper disable once InconsistentNaming
        private static readonly List<UiPanel> _panels = new List<UiPanel>();
        private static UiController _controller;

        private static int _idBase;
        private static int _idCounter;
        private static bool _dirty;
        private static float _uiScale = 1f;

        /// <summary>全局显隐热键（默认 F8）</summary>
        public static KeyCode ToggleKey { get; set; }

        /// <summary>UI 缩放 </summary>
        public static float UIScale
        {
            get { return _uiScale; }
            set
            {
                _uiScale = value;
                RequestSave();
            }
        }

        /// <summary>界面当前是否显示</summary>
        public static bool ShowGUI { get; set; }

        /// <summary>控制器是否已注册</summary>
        public static bool IsRegistered
        {
            get { return _controller != null; }
        }

        /// <summary>当前配置文件路径（<see cref="SetSaveFile"/> 设置）</summary>
        public static string SaveFile { get; private set; }

        /// <summary>已注册的全部面板</summary>
        public static List<UiPanel> Panels
        {
            get { return _panels; }
        }

        static UiFramework()
        {
            ToggleKey = KeyCode.F8;
        }

        /// <summary>
        /// 初始化框架
        /// 应在注册任何面板之前调用一次。
        /// </summary>
        public static void Initialize(string seed)
        {
            int hash = 17;
            foreach (char c in seed ?? "")
            {
                hash = hash * 31 + c;
            }
            _idBase = (hash % 999983) * 1024;
            _idCounter = 0;
        }

        /// <summary>创建并注册一个分类面板（须在 <see cref="Register"/> 之前调用）</summary>
        public static UiPanel CreatePanel(string title, float x, float y)
        {
            var panel = new UiPanel(title, x, y);
            panel.WindowID = NextWindowId();
            _panels.Add(panel);
            return panel;
        }

        /// <summary>注册控制器（创建常驻 GameObject + MonoBehaviour）</summary>
        public static void Register()
        {
            if (_controller != null) return;
            var go = new GameObject("UiFramework_Holder");
            Object.DontDestroyOnLoad(go);
            _controller = go.AddComponent<UiController>();
        }

        /// <summary>注销控制器并销毁挂载对象（mod 关闭时调用）</summary>
        public static void Unregister()
        {
            if (_controller == null) return;
            Object.Destroy(_controller.gameObject);
            _controller = null;
        }

        /// <summary>切换界面显隐（等价于按热键）</summary>
        public static void Toggle()
        {
            ShowGUI = !ShowGUI;
        }

        public static void SetSaveFile(string path)
        {
            SaveFile = path;
        }

        /// <summary>立即将当前状态写入配置文件</summary>
        public static void Save()
        {
            if (string.IsNullOrEmpty(SaveFile)) return;
            ConfigSerializer.Save(SaveFile, UIScale, _panels);
            _dirty = false;
        }

        /// <summary>从配置文件恢复设置、模块开关与面板位置；文件不存在时静默跳过</summary>
        public static void Load()
        {
            if (string.IsNullOrEmpty(SaveFile)) return;
            float scale;
            List<SavedPanel> saved;
            if (!ConfigSerializer.Load(SaveFile, out scale, out saved)) return;

            UIScale = scale;
            foreach (var sp in saved)
            {
                UiPanel panel = FindPanel(sp.Name);
                if (panel == null) continue;
                panel.WindowRect.x = sp.X;
                panel.WindowRect.y = sp.Y;
                foreach (var sm in sp.Modules)
                {
                    UiModule mod = FindModule(panel, sm.Name);
                    if (mod == null) continue;
                    mod.Enabled = sm.Enabled;
                    foreach (var kv in sm.Settings)
                    {
                        ISetting setting = FindSetting(mod, kv.Key);
                        if (setting != null) setting.SetValue(kv.Value);
                    }
                }
            }
        }

        /// <summary>标记配置已变更（由模型与控制器自动调用；保存由控制器防抖触发）</summary>
        public static void RequestSave()
        {
            _dirty = true;
        }

        /// <summary>是否有待保存的变更</summary>
        public static bool HasPendingSave()
        {
            return _dirty;
        }

        /// <summary>分配下一个唯一的 IMGUI 窗口 ID（种子化，正数）</summary>
        internal static int NextWindowId()
        {
            return _idBase + (++_idCounter);
        }

        private static UiPanel FindPanel(string title)
        {
            for (int i = 0; i < _panels.Count; i++)
            {
                if (_panels[i].Title == title) return _panels[i];
            }
            return null;
        }

        private static UiModule FindModule(UiPanel panel, string name)
        {
            for (int i = 0; i < panel.Modules.Count; i++)
            {
                if (panel.Modules[i].Name == name) return panel.Modules[i];
            }
            return null;
        }

        private static ISetting FindSetting(UiModule mod, string name)
        {
            for (int i = 0; i < mod.Settings.Count; i++)
            {
                if (mod.Settings[i].Name == name) return mod.Settings[i];
            }
            return null;
        }
    }
}

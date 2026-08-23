using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using UIFramework.Models;

namespace UIFramework.Persistence
{
    /// <summary>反序列化得到的单面板配置</summary>
    public class SavedPanel
    {
        public string Name { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public List<SavedModule> Modules { get; set; }
    }

    /// <summary>反序列化得到的单模块配置</summary>
    public class SavedModule
    {
        public string Name { get; set; }
        public bool Enabled { get; set; }
        public Dictionary<string, object> Settings { get; set; }
    }

    /// <summary> JSON 配置存取 </summary>
    public static class ConfigSerializer
    {
        private class SaveRoot
        {
            public float UiScale { get; set; }
            public Dictionary<string, SavedPanel> Panels { get; set; }
        }

        public static void Save(string path, float uiScale, List<UiPanel> panels)
        {
            try
            {
                var root = new SaveRoot();
                root.UiScale = uiScale;
                root.Panels = new Dictionary<string, SavedPanel>();

                foreach (var panel in panels)
                {
                    var sp = new SavedPanel();
                    sp.Name = panel.Title;
                    sp.X = panel.WindowRect.x;
                    sp.Y = panel.WindowRect.y;
                    sp.Modules = new List<SavedModule>();

                    foreach (var mod in panel.Modules)
                    {
                        var sm = new SavedModule();
                        sm.Name = mod.Name;
                        sm.Enabled = mod.Enabled;
                        sm.Settings = new Dictionary<string, object>();
                        foreach (var setting in mod.Settings)
                        {
                            sm.Settings[setting.Name] = setting.GetValue();
                        }
                        sp.Modules.Add(sm);
                    }
                    root.Panels[panel.Title] = sp;
                }

                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(path, JsonConvert.SerializeObject(root, Formatting.Indented));
            }
            catch (Exception e)
            {
                Debug.LogWarning("[UIFramework] Save config failed: " + e.Message);
            }
        }

        /// <summary>加载配置</summary>
        public static bool Load(string path, out float uiScale, out List<SavedPanel> panels)
        {
            uiScale = 1f;
            panels = new List<SavedPanel>();
            try
            {
                if (!File.Exists(path)) return false;
                var root = JsonConvert.DeserializeObject<SaveRoot>(File.ReadAllText(path));
                if (root == null || root.Panels == null) return false;

                uiScale = root.UiScale;
                foreach (var kv in root.Panels)
                {
                    var sp = kv.Value;
                    if (sp == null || sp.Modules == null) continue;
                    sp.Name = kv.Key;
                    panels.Add(sp);
                }
                return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[UIFramework] Load config failed: " + e.Message);
                return false;
            }
        }
    }
}

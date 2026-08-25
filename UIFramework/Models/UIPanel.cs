using System.Collections.Generic;
using UnityEngine;

namespace UIFramework.Models
{
    /// <summary>
    /// 分类面板：一个可拖拽、可滚动的窗口，内含一组 <see cref="UIModule"/>。
    /// 通过 <see cref="UIManager.CreatePanel"/> 创建并注册。
    /// </summary>
    public class UIPanel
    {
        public string Id { get; private set; }
        public string Title { get; private set; }
        public Rect WindowRect;
        public int WindowID;
        
        public Vector2 ScrollPos;

        private readonly List<UIModule> _modules = new List<UIModule>();

        public List<UIModule> Modules
        {
            get { return _modules; }
        }

        public UIPanel(string id, string title, float x, float y)
        {
            Id = id;
            Title = title;
            WindowRect = new Rect(x, y, 160, 0);

            UIManager.RegisterId(id);
        }

        /// <summary>添加一个已构造的模块</summary>
        public UIModule AddModule(UIModule module)
        {
            Modules.Add(module);
            return module;
        }

        /// <summary>创建并添加一个模块（fluent 入口）</summary>
        public UIModule AddModule(string id, string name, string desc = "", bool enabled = false)
        {
            return AddModule(new UIModule(id, name, desc, enabled));
        }
    }
}

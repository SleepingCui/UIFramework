using System.Collections.Generic;
using UnityEngine;

namespace UIFramework.Models
{
    /// <summary>
    /// 分类面板：一个可拖拽、可滚动的窗口，内含一组 <see cref="UiModule"/>。
    /// 通过 <see cref="UiFramework.CreatePanel"/> 创建并注册。
    /// </summary>
    public class UiPanel
    {
        public string Title { get; private set; }

        /// <summary>窗口位置与大小</summary>
        public Rect WindowRect;

        /// <summary>IMGUI 窗口 ID（由框架自动分配）</summary>
        public int WindowID;

        /// <summary>模块列表的滚动位置</summary>
        public Vector2 ScrollPos;

        private readonly List<UiModule> _modules = new List<UiModule>();

        public List<UiModule> Modules
        {
            get { return _modules; }
        }

        public UiPanel(string title, float x, float y)
        {
            Title = title;
            WindowRect = new Rect(x, y, 160, 0);
        }

        /// <summary>添加一个已构造的模块。</summary>
        public UiModule AddModule(UiModule module)
        {
            Modules.Add(module);
            return module;
        }

        /// <summary>创建并添加一个模块（fluent 入口）。</summary>
        public UiModule AddModule(string name, string desc = "", bool enabled = false)
        {
            return AddModule(new UiModule(name, desc, enabled));
        }
    }
}

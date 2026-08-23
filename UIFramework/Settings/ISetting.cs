using System;

namespace UIFramework.Settings
{
    /// <summary>
    /// 设置项抽象
    /// 实现类：<see cref="BoolSetting"/>、<see cref="NumberSetting"/>、<see cref="KeybindSetting"/>。
    /// </summary>
    public interface ISetting
    {
        /// <summary>设置项名称</summary>
        string Name { get; }

        /// <summary>值发生变化时触发</summary>
        event Action<ISetting> Changed;

        /// <summary>在子窗口中绘制本设置项的 UI</summary>
        void DrawUI(UiStyles styles);

        /// <summary>重置为默认值</summary>
        void Reset();

        /// <summary>返回可序列化值（bool / float / string）</summary>
        object GetValue();

        /// <summary>从反序列化值恢复</summary>
        void SetValue(object value);
    }

    /// <summary>
    /// 设置项公共基类
    /// </summary>
    public abstract class SettingBase : ISetting
    {
        public string Name { get; private set; }

        public event Action<ISetting> Changed;

        protected SettingBase(string name)
        {
            Name = name;
        }

        protected void RaiseChanged()
        {
            Action<ISetting> handler = Changed;
            if (handler != null) handler(this);
        }

        public abstract void DrawUI(UiStyles styles);
        public abstract void Reset();
        public abstract object GetValue();
        public abstract void SetValue(object value);
    }
}

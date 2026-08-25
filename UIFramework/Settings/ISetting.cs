using System;

namespace UIFramework.Settings
{
    /// <summary>
    /// 设置项抽象
    /// 实现类：<see cref="BoolSetting"/>、<see cref="NumberSetting"/>、<see cref="KeybindSetting"/>、
    /// <see cref="DropdownSetting"/>、<see cref="SegmentedSetting"/>（基类 <see cref="OptionsSettingBase"/>）。
    /// </summary>
    public interface ISetting
    {
        /// <summary>唯一 ID</summary>
        string Id { get; }

        /// <summary>设置项名称</summary>
        string Name { get; }

        /// <summary>值发生变化时触发</summary>
        event Action<ISetting> Changed;

        /// <summary>在子窗口中绘制本设置项的 UI</summary>
        void DrawUI(UIStyles styles);

        /// <summary>重置为默认值</summary>
        void Reset();

        /// <summary>返回可序列化值（bool / float / int / string）</summary>
        object GetValue();

        /// <summary>从反序列化值恢复</summary>
        void SetValue(object value);
    }

    /// <summary>
    /// 设置项公共基类
    /// </summary>
    public abstract class SettingBase : ISetting
    {
        /// <summary>唯一 ID</summary>
        public string Id { get; private set; }

        /// <summary>显示名</summary>
        public string Name { get; private set; }

        public event Action<ISetting> Changed;

        protected SettingBase(string id, string name)
        {
            Id = id;
            Name = name;
            UIManager.RegisterId(id);
        }

        protected void RaiseChanged()
        {
            Action<ISetting> handler = Changed;
            if (handler != null) handler(this);
        }

        public abstract void DrawUI(UIStyles styles);
        public abstract void Reset();
        public abstract object GetValue();
        public abstract void SetValue(object value);
    }
}

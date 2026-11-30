using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	public abstract class DebugDisplaySettingsPanel : IDebugDisplaySettingsPanelDisposable, IDebugDisplaySettingsPanel, IDisposable
	{
		private readonly List<DebugUI.Widget> m_Widgets;

		private readonly DisplayInfoAttribute m_DisplayInfo;

		public virtual string PanelName
		{
			get
			{
				return null;
			}
		}

		public virtual int Order
		{
			get
			{
				return 0;
			}
		}

		public DebugUI.Widget[] Widgets
		{
			get
			{
				return null;
			}
		}

		public virtual DebugUI.Flags Flags
		{
			get
			{
				return DebugUI.Flags.None;
			}
		}

		protected void AddWidget(DebugUI.Widget widget)
		{
		}

		protected void Clear()
		{
		}

		public virtual void Dispose()
		{
		}
	}
	public abstract class DebugDisplaySettingsPanel<T> : DebugDisplaySettingsPanel where T : IDebugDisplaySettingsData
	{
		internal T m_Data;

		public T data
		{
			get
			{
				return default(T);
			}
			internal set
			{
			}
		}

		protected DebugDisplaySettingsPanel(T data)
		{
		}
	}
}

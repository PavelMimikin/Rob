using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering
{
	public class DebugDisplaySettingsStats<TProfileId> : IDebugDisplaySettingsData, IDebugDisplaySettingsQuery where TProfileId : Enum
	{
		[DisplayInfo(name = "Display Stats", order = int.MinValue)]
		private class StatsPanel : DebugDisplaySettingsPanel
		{
			private readonly DebugDisplaySettingsStats<TProfileId> m_Data;

			public override DebugUI.Flags Flags
			{
				get
				{
					return DebugUI.Flags.None;
				}
			}

			public StatsPanel(DebugDisplaySettingsStats<TProfileId> displaySettingsStats)
			{
			}

			public override void Dispose()
			{
			}
		}

		[CompilerGenerated]
		private readonly DebugDisplayStats<TProfileId> _003CdebugDisplayStats_003Ek__BackingField;

		public DebugDisplayStats<TProfileId> debugDisplayStats
		{
			[CompilerGenerated]
			get
			{
				return _003CdebugDisplayStats_003Ek__BackingField;
			}
		}

		public bool AreAnySettingsActive
		{
			get
			{
				return false;
			}
		}

		public DebugDisplaySettingsStats(DebugDisplayStats<TProfileId> debugDisplayStats)
		{
		}

		public IDebugDisplaySettingsPanelDisposable CreatePanel()
		{
			return null;
		}
	}
}

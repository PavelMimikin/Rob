using System;

namespace UnityEngine.Rendering;

public class DebugDisplaySettingsStats<TProfileId> : IDebugDisplaySettingsData, IDebugDisplaySettingsQuery where TProfileId : Enum
{
	[DisplayInfo(name = "Display Stats", order = int.MinValue)]
	private class StatsPanel : DebugDisplaySettingsPanel
	{
		private readonly DebugDisplaySettingsStats<TProfileId> m_Data;

		public override DebugUI.Flags Flags => DebugUI.Flags.None;

		public StatsPanel(DebugDisplaySettingsStats<TProfileId> displaySettingsStats)
		{
		}

		public override void Dispose()
		{
		}
	}

	public DebugDisplayStats<TProfileId> debugDisplayStats { get; }

	public bool AreAnySettingsActive => false;

	public DebugDisplaySettingsStats(DebugDisplayStats<TProfileId> debugDisplayStats)
	{
	}

	public IDebugDisplaySettingsPanelDisposable CreatePanel()
	{
		return null;
	}
}

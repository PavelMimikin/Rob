using Game.Shared.Models.Screens;

namespace Game.Global.SettingsDialog
{
	public class SettingsDialogModel : ScreenModel
	{
		public bool SurrenderToFedsIsInteractive { get; set; }

		public bool SuicideIsInteractive { get; set; }

		public long SuicideTime { get; set; }

		public bool ChangeRegionIsInteractive { get; set; }
	}
}

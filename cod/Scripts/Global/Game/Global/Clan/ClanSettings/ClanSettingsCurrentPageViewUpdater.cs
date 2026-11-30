using Core.Updater;
using UI;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanSettingsCurrentPageViewUpdater : IUpdater
	{
		private readonly TextLabel<int, int> _pageView;

		private readonly ClanSettingsDialogModel _dialog;

		public ClanSettingsCurrentPageViewUpdater(TextLabel<int, int> pageView, ClanSettingsDialogModel dialog)
		{
		}

		public void Update()
		{
		}
	}
}

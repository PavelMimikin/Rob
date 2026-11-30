using Core.Updater;
using Game.Common;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanSettingsLanguageDialogUpdater : IUpdater
	{
		private readonly ClanSettingsDialogModel _dialogModel;

		private readonly ClanSettingsDialogView _view;

		private int _wasLanguageIndex;

		public ClanSettingsLanguageDialogUpdater(ClanSettingsDialogModel dialogModel, ClanSettingsDialogView view, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}

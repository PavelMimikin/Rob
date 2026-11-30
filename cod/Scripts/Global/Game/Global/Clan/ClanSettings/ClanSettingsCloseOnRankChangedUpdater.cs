using Core.Updater;
using Game.Common;
using Game.Global.Clan.ClanDialog;
using Game.Global.Clan.Model;
using Game.Shared.Models;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanSettingsCloseOnRankChangedUpdater : IUpdater
	{
		private readonly ClanDialogModel _clanDialogModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly ClanSettingsDialogModel _dialogModel;

		private readonly ClanModel _clanModel;

		private readonly ClanLocalization _clanLocalization;

		private readonly GlobalUISoundModel _uiSoundModel;

		private bool _isTriggered;

		public ClanSettingsCloseOnRankChangedUpdater(GlobalModel globalModel, ClanSettingsDialogModel dialogModel, ClanModel clanModel, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}

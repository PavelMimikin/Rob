using Core.Updater;
using Game.Common;
using Game.Global.Clan.Model;
using Game.Global.ModalDialog;
using Game.Shared.Models;

namespace Game.Global.Clan.ClanDialog.Updater
{
	internal class ClanModalInviteByRanksChangeUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly ClanLocalization _clanLocalization;

		private readonly GlobalUISoundModel _uiSoundModel;

		private bool _isTriggered;

		public ClanModalInviteByRanksChangeUpdater(GlobalModel globalModel, ModalDialogModel modalDialogModel, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}

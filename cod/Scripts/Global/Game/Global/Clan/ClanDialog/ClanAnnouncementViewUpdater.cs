using Core.Updater;
using Game.Common;
using Game.Global.Clan.Model;
using Game.Shared.Models;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanAnnouncementViewUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly ClanLocalization _clanLocalization;

		private readonly ClanAnnouncementView _view;

		private readonly ClanDialogModel _dialogModel;

		private bool _isAnnouncementEdit;

		private readonly GlobalUISoundModel _uiSoundModel;

		public ClanAnnouncementViewUpdater(GlobalModel globalModel, ClanAnnouncementView view, ClanDialogModel dialogModel, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		private void UpdateAnnouncement()
		{
		}
	}
}

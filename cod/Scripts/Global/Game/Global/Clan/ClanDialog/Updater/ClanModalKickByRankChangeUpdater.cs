using Core.Updater;
using Game.Global.ContextActions;
using Game.Global.ModalDialog;
using Game.Shared.Models;

namespace Game.Global.Clan.ClanDialog.Updater
{
	internal class ClanModalKickByRankChangeUpdater : IUpdater
	{
		private readonly GeneralContextActionRules _contextActionRules;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly ClanLocalization _clanLocalization;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly long _publicId;

		private bool _isTriggered;

		public ClanModalKickByRankChangeUpdater(GeneralContextActionRules contextActionRules, ModalDialogModel modalDialogModel, PersonalNotificationModel personalNotificationModel, ClanLocalization clanLocalization, GlobalUISoundModel uiSoundModel, long publicId)
		{
		}

		public void Update()
		{
		}
	}
}

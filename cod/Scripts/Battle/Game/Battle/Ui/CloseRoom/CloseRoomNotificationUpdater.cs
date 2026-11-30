using Core;
using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Common;
using Game.Global;
using Game.Shared.Models;
using Models.References.Battle;

namespace Game.Battle.Ui.CloseRoom
{
	public class CloseRoomNotificationUpdater : IUpdater
	{
		private readonly CloseRoomView _view;

		private readonly BattleModel _battleModel;

		private readonly GlobalNotificationModel _notificationModel;

		private readonly GlobalNotificationDescription _globalNotificationDescription;

		private readonly GlobalNotificationKeys _globalNotificationKeys;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private bool _show;

		private PlayerRoleDescription _role;

		public CloseRoomNotificationUpdater(CloseRoomView view, BattleModel battleModel, GlobalNotificationModel notificationModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateStatus(bool show)
		{
		}
	}
}

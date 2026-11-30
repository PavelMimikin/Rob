using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global;
using Network.Connections;

namespace Game.Battle.UiUpdater.PopupDialogNotification
{
	public class BattlePopupNotificationUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IUpdater _updaters;

		private readonly IUpdater _popupNotificationDialogModelUpdater;

		public BattlePopupNotificationUpdater(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, INow now, LocalizationKeys localizationKeys, IRoomConnections roomConnections, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}

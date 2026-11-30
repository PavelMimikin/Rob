using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentModels;
using Game.Global.UI.Tooltip;
using Game.Shared.Models;

namespace Game.Battle.Inventory
{
	public class TouchClickableItemsUpdater : UpdaterPoolItem, IUpdater
	{
		private const float _tooltipPressTime = 0.25f;

		private IBattleEntitiesModel _battleEntitiesModel;

		private TooltipModel _tooltipModel;

		private InventoryModels _inventoryModels;

		private readonly FastMoveOnClick _fastMoveOnClick;

		public TouchClickableItemsUpdater Init(InventoryModels inventoryModels, IBattleEntitiesModel battleEntitiesModel, CurrentInventoryModel currentInventoryModel, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, BattleScreenContent content)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}

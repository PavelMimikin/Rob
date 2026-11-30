using Game.Battle.BattleScreenContentModels;
using Game.Global.UI.Tooltip;
using Game.Shared.Models;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public class FastMoveOnClick
	{
		private IBattleEntitiesModel _battleEntitiesModel;

		private CurrentInventoryModel _currentInventoryModel;

		private InventoryModels _inventoryModels;

		private PersonalNotificationModel _personalNotificationModel;

		private NotificationError _notificationError;

		private LocalizationKeys _localization;

		private TooltipModel _tooltipModel;

		private IItemMoveContext _lastSentContext;

		private InventoryItemDescription _lastSentItem;

		private int _lastSentItemCount;

		public bool HasLastSentContext
		{
			get
			{
				return false;
			}
		}

		public void Init(IBattleEntitiesModel battleEntitiesModel, CurrentInventoryModel currentInventoryModel, InventoryModels inventoryModels, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, LocalizationKeys localization, TooltipModel tooltipModel)
		{
		}

		public void Clear()
		{
		}

		public bool IsLastSent(IItemMoveContext context)
		{
			return false;
		}

		public void TryRepeatLastFastMove(BlockedSlotsModel blockedSlotsModel)
		{
		}

		public void FastMove(IItemMoveContext context)
		{
		}

		private void ShowNotification(NotificationError.Type errorType)
		{
		}

		private void DiscardTooltip()
		{
		}
	}
}

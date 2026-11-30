using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.EntityModel.Player;
using Game.Global.UI.Tooltip;
using Game.Shared.Models;
using UI;

namespace Game.Battle.Inventory
{
	public class KeyboardClickableItemsUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly FastMoveOnClick _fastMoveOnClick;

		private IBattleEntitiesModel _battleEntitiesModel;

		private InputActions.BattleActions _battleActions;

		private PersonalNotificationModel _personalNotificationModel;

		private NotificationError _notificationError;

		private TooltipModel _tooltipModel;

		private InventoryModels _inventoryModels;

		private CurrentInventoryModel _currentInventoryModel;

		private float _lastClickTime;

		private IItemMoveContext _transferHoldContext;

		private int _lastTransferItemCount;

		private readonly Queue<IItemMoveContext> _contextQueue;

		public KeyboardClickableItemsUpdater Init(InventoryModels inventoryModels, CurrentInventoryModel currentInventoryModel, BattleModel battleModel, InputActions.BattleActions battleActions, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, BattleScreenContent content)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void TryFastMove(PlayerEntityModel player)
		{
		}

		private void TryCloseTooltip(IItemMoveContext context)
		{
		}

		private bool IsDoubleClick(PointerButtonView view)
		{
			return false;
		}

		private bool IsFastMoveInventoryClick(PointerButtonView view)
		{
			return false;
		}

		private bool IsTransferHoldHover(IItemMoveContext context, PointerButtonView view)
		{
			return false;
		}

		private void AddFastMoveQueue(IItemMoveContext context)
		{
		}

		private bool IsDeleteHoldClick(IItemMoveContext context, PointerButtonView view)
		{
			return false;
		}

		private void TryUnsetOnClick(PlayerEntityModel player, IItemMoveContext context)
		{
		}

		private void ShowNotification(NotificationError.Type errorType)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}

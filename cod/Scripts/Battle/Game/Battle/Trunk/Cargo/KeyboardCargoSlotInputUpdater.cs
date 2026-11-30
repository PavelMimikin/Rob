using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.Inventory;
using Game.Global.UI.Tooltip;
using Game.Shared.Models;
using Models.Models.CargoInventorySlot;
using Models.References.Cargo;

namespace Game.Battle.Trunk.Cargo
{
	public class KeyboardCargoSlotInputUpdater : UpdaterPoolItem, IUpdater
	{
		private CargoInventorySlotView _slotView;

		private CargoInventorySlotModel _slotModel;

		private GlobalUISoundModel _uiSoundModel;

		private InventoryDialogModel _inventoryDialogModel;

		private BecomeRobberNotificationModel _becomeRobberNotificationModel;

		private UnavailableTargetActionsKeys _unavailableKeys;

		private PersonalNotificationModel _personalNotificationModel;

		private BattleModel _battleModel;

		private CargoDescription _cargo;

		private bool _isSelectedForTooltip;

		private TooltipModel _tooltipModel;

		public KeyboardCargoSlotInputUpdater Init(CargoInventorySlotView slotView, CargoInventorySlotModel slotModel, GlobalUISoundModel uiSoundModel, InventoryDialogModel inventoryDialogModel, BecomeRobberNotificationModel becomeRobberNotificationModel, UnavailableTargetActionsKeys unavailableKeys, PersonalNotificationModel personalNotificationModel, BattleModel battleModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateCargoTakeButton()
		{
		}

		private void TakeCargo()
		{
		}

		private void UpdateCargoTooltipOpen()
		{
		}

		private void UpdateCargoTooltipClose()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}

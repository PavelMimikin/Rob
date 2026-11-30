using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Equipment;
using Models.Models.EquipSlotModel;

namespace Game.Battle.Inventory
{
	public class EquipmentSlotGlowUpdater : UpdaterPoolItem, IUpdater
	{
		private IEquipSlotModel _slotModel;

		private InventoryItemView _view;

		private InventoryDragAndDropModel _inventoryDragAndDropModel;

		private IItemMoveContext _equipItemMoveContext;

		private UseItemsRule _useItemsRule;

		private BlockedSlotsModel _blockedSlotsModel;

		public EquipmentSlotGlowUpdater Init(IEquipSlotModel slotModel, InventoryItemView view, InventoryDragAndDropModel inventoryDragAndDropModel, IItemMoveContext equipItemMoveContext, UseItemsRule useItemsRule, BlockedSlotsModel blockedSlotsModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private bool CanSetEquip(IItemMoveContext fromContext)
		{
			return false;
		}

		private bool IsPassedAllRequirements(IItemMoveContext fromContext)
		{
			return false;
		}

		void IUpdater.Update()
		{
		}
	}
}

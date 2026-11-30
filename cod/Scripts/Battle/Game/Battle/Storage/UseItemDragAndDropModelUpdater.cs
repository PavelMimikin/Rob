using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Equipment;
using Game.Battle.Inventory;

namespace Game.Battle.Storage
{
	public class UseItemDragAndDropModelUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryDragAndDropModel _inventoryDragAndDropModel;

		private UseItemDragAndDropModel _useItemDragAndDropViewModel;

		private UseItemsRule _useItemsRule;

		private BlockedSlotsModel _blockedSlotsModel;

		public UseItemDragAndDropModelUpdater Init(InventoryDragAndDropModel inventoryDragAndDropModel, UseItemDragAndDropModel useItemDragAndDropViewModel, UseItemsRule useItemsRule, BlockedSlotsModel blockedSlotsModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private bool IsPassedAllRequirements(IItemMoveContext fromContext, IItemMoveContext toContext)
		{
			return false;
		}

		void IUpdater.Update()
		{
		}
	}
}

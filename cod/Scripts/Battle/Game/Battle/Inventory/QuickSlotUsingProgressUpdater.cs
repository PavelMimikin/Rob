using Core.Updater;
using Game.Battle.Inventory.Progress;
using Models.Models.SelectedQuickSlot;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public class QuickSlotUsingProgressUpdater : IUpdater
	{
		private readonly IItemMoveContext _itemMoveContext;

		private readonly QuickSlotItemView _quickSlotItemView;

		private readonly InventoryProgressItemModel _inventoryProgressItemModel;

		private readonly QuickSlotDescription _quickSlotDescription;

		private float _lastProgress;

		public QuickSlotUsingProgressUpdater(IItemMoveContext itemMoveContext, QuickSlotItemView quickSlotItemView, InventoryProgressItemModel inventoryProgressItemModel, SelectedQuickSlotModel selectedQuickSlotModel, QuickSlotDescription quickSlotDescription)
		{
		}

		public void Update()
		{
		}
	}
}

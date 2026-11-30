using Core.Updater;
using Game.Battle.Inventory.Progress;
using Game.Battle.Inventory.Slot;
using Models.Models.DurabilityModel;
using Models.Models.InventoryItemModel;
using Models.Models.LastQuickSlot;
using Models.Models.SelectedQuickSlot;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public class QuickSlotSelectedUpdater : IUpdater
	{
		private readonly QuickSlotDescription _quickSlotDescription;

		private readonly IInventoryItemModel _itemModel;

		private readonly SelectedQuickSlotModel _selectedQuickSlotModel;

		private readonly LastQuickSlotModel _lastQuickSlotModel;

		private readonly IDurabilityModel _durabilityModel;

		private readonly IItemSelectedView _view;

		private readonly InventoryProgressItemModel _inventoryProgressItemModel;

		private readonly IItemMoveContext _itemMoveContext;

		private bool _isSelected;

		public QuickSlotSelectedUpdater(QuickSlotDescription quickSlotDescription, IInventoryItemModel itemModel, SelectedQuickSlotModel selectedQuickSlotModel, LastQuickSlotModel lastQuickSlotModel, IItemSelectedView view, InventoryProgressItemModel inventoryProgressItemModel, IItemMoveContext itemMoveContext)
		{
		}

		public void Update()
		{
		}
	}
}

using System.Collections.Generic;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Global.Inventory;
using Models.Models.InventoryModel;
using Models.References.Inventory;
using Models.References.Roulette;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog
{
	public class RouletteChipSelectionViewsUpdater : IUpdater
	{
		private readonly RouletteDialogModel _dialogModel;

		private readonly GroupsInventoryItemsModel _groupsInventoryItemsModel;

		private readonly ChangedSlotsInventoryModel _changedSlotsInventoryModel;

		private readonly IInventoryModel _playerInventory;

		private readonly Dictionary<RouletteChipDescription, RouletteChipSelectionView> _selectionViews;

		private readonly RouletteSelectionView _emptySelectionView;

		private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		private readonly HashSet<RouletteChipDescription> _changedChips;

		public RouletteChipSelectionViewsUpdater(RouletteDialogModel dialogModel, GroupsInventoryItemsModel groupsInventoryItemsModel, ChangedSlotsInventoryModel changedSlotsInventoryModel, IInventoryModel playerInventory, Dictionary<RouletteChipDescription, RouletteChipSelectionView> selectionViews, RouletteSelectionView emptySelectionView, InventoryItemViewDescriptions inventoryItemViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private void TryAddToChangeQueue(InventoryItemDescription wasValue)
		{
		}

		private void UpdateChipSelect(RouletteChipDescription description, RouletteChipSelectionView selectionView)
		{
		}

		private void UpdateChipCount(RouletteChipDescription chipDescription, RouletteChipSelectionView selectionView)
		{
		}
	}
}

using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Equipment;

namespace Game.Battle.Inventory.HighlightedItems
{
	public class HighlightedItemsUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryDragAndDropModel _inventoryDragAndDropModel;

		private UseItemsRule _useItemsRule;

		private List<IInventoryItemMoveContext> _itemMoveContexts;

		private HighlightedItemsModel _highlightedItemsModel;

		private bool _isDragStarted;

		public HighlightedItemsUpdater Init(InventoryDragAndDropModel inventoryDragAndDropModel, UseItemsRule useItemsRule, List<IInventoryItemMoveContext> itemMoveContexts, HighlightedItemsModel highlightedItemsModel)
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

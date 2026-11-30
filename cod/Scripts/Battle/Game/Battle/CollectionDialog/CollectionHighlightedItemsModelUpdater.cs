using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Battle.Inventory.HighlightedItems;

namespace Game.Battle.CollectionDialog
{
	public class CollectionHighlightedItemsModelUpdater : UpdaterPoolItem, IUpdater
	{
		private HighlightedItemsModel _highlightedItemsModel;

		private InventoryDragAndDropModel _inventoryDragAndDropModel;

		private List<IInventoryItemMoveContext> _itemMoveContexts;

		private InventoryIntention _inventoryIntention;

		private bool _isDragStarted;

		public CollectionHighlightedItemsModelUpdater Init(HighlightedItemsModel highlightedItemsModel, InventoryDragAndDropModel inventoryDragAndDropModel, List<IInventoryItemMoveContext> itemMoveContexts, InventoryIntention inventoryIntention)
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

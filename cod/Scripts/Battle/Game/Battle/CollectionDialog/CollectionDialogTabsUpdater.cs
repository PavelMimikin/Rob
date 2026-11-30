using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Global.Inventory;
using Game.UI;
using Models.References.Collection;

namespace Game.Battle.CollectionDialog
{
	public class CollectionDialogTabsUpdater : UpdaterPoolItem, IUpdater
	{
		private EnumValue<CollectionTableSlotDescription> _currentTab;

		private HashSet<CollectionTableSlotDescription> _availableCollectionTableSlots;

		private CollectionDialogView _view;

		private InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		private List<CollectionDialogView.CollectionTabView> _tabViews;

		public CollectionDialogTabsUpdater Init(EnumValue<CollectionTableSlotDescription> currentTab, ClickableItemsModel<CollectionTableSlotDescription> clickableItemsModel, HashSet<CollectionTableSlotDescription> availableCollectionTableSlots, CollectionDialogView view, InventoryItemViewDescriptions inventoryItemViewDescriptions)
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

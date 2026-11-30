using Content.ContentWrappers;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Battle.Inventory.Slot;
using UnityEngine;

namespace Game.Battle.CollectionDialog
{
	public class ItemSlotCollectionUpdater : UpdaterPoolItem, IUpdater
	{
		private PooledLoadedComponentContent<InventoryItemCollectionView> _inventoryItemCollectionView;

		private CollectionItemMoveContext _collectionItemMoveContext;

		private IDisposableContent<InventoryItemCollectionView> _itemSlotCollectionContent;

		public ItemSlotCollectionUpdater Init(InventoryScreenContent inventoryScreenContent, CollectionItemMoveContext collectionItemMoveContext, RectTransform compositeParent)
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

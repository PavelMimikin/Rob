using Content.ContentWrappers;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Models.Models.InventorySlotModel;
using UnityEngine;

namespace Game.Battle.Inventory.HighlightedItems
{
	public class HighlightedItemUpdater : UpdaterPoolItem, IUpdater
	{
		private HighlightedItemsModel _highlightedItemsModel;

		private PooledLoadedComponentContent<InventorySelectedView> _pool;

		private IInventorySlotModel _inventorySlotModel;

		private Transform _parent;

		private IDisposableContent<InventorySelectedView> _selectedView;

		private bool _isHighlighted;

		public HighlightedItemUpdater Init(BattleModel battleModel, BattleScreenContent battleScreenContent, IInventorySlotModel inventorySlotModel, Transform parent)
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

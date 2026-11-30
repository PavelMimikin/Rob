using Content.ContentWrappers;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Models.Models.GatherSettlementCollections;
using Models.Models.InventoryItemModel;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class InventoryCellCollectableUpdater : UpdaterPoolItem, IUpdater
	{
		private GatherSettlementCollectionsModel _gatherSettlementCollectionsModel;

		private PooledLoadedComponentContent<Transform> _template;

		private IInventoryItemModel _inventoryItemModel;

		private Transform _compositeParent;

		private IDisposableContent<Transform> _disposableContent;

		private bool _needShow;

		public InventoryCellCollectableUpdater Init(BattleModel battleModel, InventoryScreenContent inventoryScreenContent, IInventoryItemModel inventoryItemModel, Transform compositeParent)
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

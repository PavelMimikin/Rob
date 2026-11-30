using Content.ContentWrappers;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Models.Models.InventorySlotModel;
using UnityEngine;

namespace Game.Battle.Inventory.RestrictedCells
{
	public class InventoryRestrictedShadowUpdater : UpdaterPoolItem, IUpdater
	{
		private RestrictedCellsModel _restrictedCellsModel;

		private PooledLoadedComponentContent<Transform> _restrictedShadowPool;

		private IInventorySlotModel _inventorySlotModel;

		private IDisposableContent<Transform> _restrictedShadowContent;

		private Transform _parent;

		private bool _isActive;

		public InventoryRestrictedShadowUpdater Init(BattleModel battleModel, InventoryScreenContent inventoryScreenContent, IInventorySlotModel inventorySlotModel, Transform parent)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void GenerateRestrictedShadow()
		{
		}

		private void DisposeRestrictedShadow()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}

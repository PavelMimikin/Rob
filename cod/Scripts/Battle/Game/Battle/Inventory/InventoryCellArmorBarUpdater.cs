using Content.ContentWrappers;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Models.Models.AmmoModel;
using Models.Models.InventoryItemModel;
using UI;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class InventoryCellArmorBarUpdater : UpdaterPoolItem, IUpdater
	{
		private PooledLoadedComponentContent<SegmentedHealthBarView> _inventoryItemArmorView;

		private IInventoryItemModel _inventoryItemModel;

		private IAmmoModel _ammoModel;

		private IDisposableContent<SegmentedHealthBarView> _armorBarContent;

		public InventoryCellArmorBarUpdater Init(InventoryScreenContent inventoryScreenContent, IInventoryItemModel inventoryItemModel, IAmmoModel ammoModel, RectTransform compositeParent)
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

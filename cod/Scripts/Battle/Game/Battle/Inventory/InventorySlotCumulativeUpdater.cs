using System;
using System.Runtime.CompilerServices;
using Content.ContentWrappers;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory.Slot;
using Models.Models.CumulativePointsModel;
using Models.Models.InventoryItemModel;
using UnityEngine;

namespace Game.Battle.Inventory
{
	internal class InventorySlotCumulativeUpdater : UpdaterPoolItem, IUpdater
	{
		private PooledLoadedComponentContent<InventoryItemCumulativeView> _inventoryItemCumulativeView;

		private IInventoryItemModel _itemModel;

		private ICumulativePointsModel _slotModelCumulativePointsModel;

		private IDisposableContent<InventoryItemCumulativeView> _itemSlotCumulativeViewContent;

		[TupleElementNames(new string[] { "current", "max" })]
		private ValueTuple<int, int> _data;

		public InventorySlotCumulativeUpdater Init(InventoryScreenContent inventoryScreenContent, IInventoryItemModel itemModel, ICumulativePointsModel slotModelCumulativePointsModel, RectTransform compositeParent)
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

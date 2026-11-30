using System;
using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Plot.VehicleBench;
using Game.Battle.Inventory;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class CarBenchDropAreaInputUpdater : UpdaterPoolItem, IUpdater
	{
		private List<ValueTuple<VehicleBenchItemView, IItemMoveContext>> _items;

		private InventoryDragAndDropModel _dragAndDropModel;

		private ItemMoveModel _itemMoveModel;

		private BlockedSlotsModel _blockedSlotsModel;

		public CarBenchDropAreaInputUpdater Init(InventoryModels inventoryModels, List<ValueTuple<VehicleBenchItemView, IItemMoveContext>> items, BlockedSlotsModel blockedSlotsModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateSlot(VehicleBenchItemView view, IItemMoveContext to)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}

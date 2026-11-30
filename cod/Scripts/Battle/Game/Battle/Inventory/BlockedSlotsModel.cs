using System;
using System.Collections.Generic;
using Game.Battle.Builder;
using Game.Battle.Entities.Plot.VehicleBench;
using Models.Models.EquipSlotModel;
using Models.Models.InventoryItemModel;
using Models.Models.InventorySlotModel;
using Models.Models.PocketSlotModel;

namespace Game.Battle.Inventory
{
	public class BlockedSlotsModel
	{
		private readonly Dictionary<IInventorySlotModel, byte> _inventorySlots;

		private readonly Dictionary<IPocketSlotModel, byte> _pocketSlots;

		private readonly Dictionary<IEquipSlotModel, byte> _equipSlots;

		private readonly Dictionary<IInventorySlotModel, byte> _externalInventorySlots;

		private readonly Dictionary<IInventorySlotModel, byte> _traderSlots;

		private readonly Dictionary<IVehicleBenchSlotModel, byte> _carBenchSlots;

		private readonly Dictionary<IVehicleBenchSlotModel, byte> _helicopterBenchSlots;

		private readonly Dictionary<IInventoryItemModel, byte> _carUpgradeSlots;

		private readonly Dictionary<BuilderSlotModel, byte> _builderSlots;

		private readonly Dictionary<IInventorySlotModel, byte> _copSalarySlots;

		private readonly Queue<ValueTuple<long, IItemMoveContext>> _timeline;

		public long Peek
		{
			get
			{
				return 0L;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public bool IsBlocked(IItemMoveContext context)
		{
			return false;
		}

		public void AddBlock(IItemMoveContext context)
		{
		}

		public void RemoveBlock(IItemMoveContext context)
		{
		}

		public void RemoveBlockByTime(long tickIndex, IItemMoveContext slot)
		{
		}

		public void Dequeue()
		{
		}

		private void AddToCounter<T>(Dictionary<T, byte> counter, T slot)
		{
		}

		private void RemoveFromCounter<T>(Dictionary<T, byte> counter, T slot)
		{
		}
	}
}

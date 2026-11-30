using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public class BusySlotsModel
	{
		private readonly Dictionary<IInventorySlotModel, InventoryItemCellsSize> _items;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<IInventorySlotModel, InventoryItemCellsSize> _003CItems_003Ek__BackingField;

		public ReadOnly.Dictionary<IInventorySlotModel, InventoryItemCellsSize> Items
		{
			[CompilerGenerated]
			get
			{
				return _003CItems_003Ek__BackingField;
			}
		}

		public int BusyCount { get; private set; }

		public bool HasBusySlots
		{
			get
			{
				return false;
			}
		}

		public void Add(IInventorySlotModel slotModel)
		{
		}

		public void Remove(IInventorySlotModel slotModel)
		{
		}

		public void Clear()
		{
		}
	}
}

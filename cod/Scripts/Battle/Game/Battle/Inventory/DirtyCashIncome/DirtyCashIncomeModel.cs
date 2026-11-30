using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Models.InventorySlotModel;
using Models.Utils.Collections;

namespace Game.Battle.Inventory.DirtyCashIncome
{
	public class DirtyCashIncomeModel
	{
		[TupleElementNames(new string[] { "amount", "tsToCanShow" })]
		private readonly Dictionary<IInventorySlotModel, ValueTuple<int, long>> _newInventoryItems;

		[TupleElementNames(new string[] { "endTickIndex", "slot", "addedAmount" })]
		private readonly Queue<ValueTuple<long, IInventorySlotModel, int>> _itemsToAdd;

		[TupleElementNames(new string[] { "amount", "tsToCanShow" })]
		[CompilerGenerated]
		private readonly ReadOnlyDictionaryNonAlloc<IInventorySlotModel, ValueTuple<int, long>> _003CNewInventoryItems_003Ek__BackingField;

		[TupleElementNames(new string[] { "amount", "tsToCanShow" })]
		public ReadOnlyDictionaryNonAlloc<IInventorySlotModel, ValueTuple<int, long>> NewInventoryItems
		{
			[CompilerGenerated]
			get
			{
				return _003CNewInventoryItems_003Ek__BackingField;
			}
		}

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

		public void Add(long endTickIndex, IInventorySlotModel slot, int amount)
		{
		}

		public void ReleaseByTime(long tsToCanShow)
		{
		}

		public void RemoveNewInventoryItem(IInventorySlotModel slotModel)
		{
		}
	}
}

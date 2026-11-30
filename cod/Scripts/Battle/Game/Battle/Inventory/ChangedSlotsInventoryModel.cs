using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public class ChangedSlotsInventoryModel
	{
		private readonly List<IInventorySlotModel> _slotsWithAddedItems;

		[TupleElementNames(new string[] { "slot", "wasValue" })]
		private readonly List<ValueTuple<IInventorySlotModel, InventoryItemDescription>> _slotsWithRemovedItems;

		public readonly ReadOnly.List<IInventorySlotModel> SlotsWithAddedItems;

		[TupleElementNames(new string[] { "slot", "wasValue" })]
		public readonly ReadOnly.List<ValueTuple<IInventorySlotModel, InventoryItemDescription>> SlotsWithRemovedItems;

		public void Clear()
		{
		}

		public void Add(IInventorySlotModel slot)
		{
		}

		public void Remove(IInventorySlotModel slot, InventoryItemDescription wasValue)
		{
		}
	}
}

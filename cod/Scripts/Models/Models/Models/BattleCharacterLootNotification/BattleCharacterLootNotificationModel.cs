using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Inventory;

namespace Models.Models.BattleCharacterLootNotification
{
	public class BattleCharacterLootNotificationModel
	{
		[TupleElementNames(new string[] { "Item", "Amount", "IsLost" })]
		private readonly List<ValueTuple<InventoryItemDescription, int, bool>> _items;

		[TupleElementNames(new string[] { "Item", "Amount", "IsLost" })]
		public IReadOnlyCollection<ValueTuple<InventoryItemDescription, int, bool>> Items
		{
			get
			{
				return null;
			}
		}

		public void LootReceived(InventoryItemDescription item, int amount)
		{
		}

		public void LootLost(InventoryItemDescription item, int amount)
		{
		}

		private void Add(InventoryItemDescription item, int amount, bool isLost)
		{
		}

		public void Clear()
		{
		}
	}
}

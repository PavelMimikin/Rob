using System;
using System.Collections.Generic;
using Framework.Core.Collections;
using Models.References.Inventory;

namespace Models.Models.InventoryLootBuffer
{
	public class InventoryLootBuffer
	{
		private static readonly System.Random _random;

		private readonly Dictionary<InventoryItemDescription, LootInventoryItem> _stackableItems;

		private readonly List<LootInventoryItem> _allItems;

		private readonly ReadOnly.List<LootInventoryItem> _result;

		public InventoryLootBuffer(int startSize)
		{
		}

		public void Add(InventoryItemDescription item, int stackAmount, int ammoOrArmor, int durability, int cumulativePoints)
		{
		}

		public ReadOnly.List<LootInventoryItem> GetLoot()
		{
			return null;
		}

		private void Shuffle(List<LootInventoryItem> allItems)
		{
		}

		public void Reset()
		{
		}
	}
}

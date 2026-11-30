using System.Collections.Generic;
using Models.Inventory.InventoryItemsSearch.Sources;

namespace Models.Inventory.InventoryItemsSearch
{
	public class InventoryItemsSearchSources
	{
		public readonly List<InventoryModelInventoryItemsSearchSource> Inventories;

		public readonly List<MoneyWorkbenchInventoryItemsSearchSource> MoneyWorkbenches;

		public readonly List<CharacterLaunderingInventoryItemsSearchSource> CharacterLaunderings;

		public void Clear()
		{
		}
	}
}

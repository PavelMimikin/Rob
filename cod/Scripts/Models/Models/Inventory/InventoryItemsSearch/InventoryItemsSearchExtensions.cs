using System.Collections.Generic;
using Models.Inventory.InventoryItemsSearch.Sources;
using Models.References;
using Models.References.Inventory;

namespace Models.Inventory.InventoryItemsSearch
{
	public static class InventoryItemsSearchExtensions
	{
		private static readonly InventoryItemsSearchResult _inventoryItemsSearchResult;

		public static bool SearchItemsForPrice(InventoryItemsSearchSources searchSources, InventoryItemsPrice inventoryItemsPrice, InventoryItemsSearchResult searchResult)
		{
			return false;
		}

		public static bool SearchItemForPrice(InventoryItemsSearchSources searchSources, InventoryItemDescription item, int amount, InventoryItemsSearchResult searchResult)
		{
			return false;
		}

		public static void CountItems(InventoryItemsSearchSources searchSources, IReadOnlyCollection<InventoryItemDescription> items, Dictionary<InventoryItemDescription, int> countResult)
		{
		}

		public static int CountItem(InventoryItemsSearchSources searchSources, InventoryItemDescription item)
		{
			return 0;
		}

		private static int SearchItem(InventoryItemsSearchSources searchSources, InventoryItemDescription item, int amount, InventoryItemsSearchResult searchResult)
		{
			return 0;
		}

		private static int SearchItemInInventories(IReadOnlyList<InventoryModelInventoryItemsSearchSource> inventories, InventoryItemDescription item, int amount, InventoryItemsSearchResult searchResult)
		{
			return 0;
		}

		private static int SearchItemInMoneyWorkbenches(IReadOnlyList<MoneyWorkbenchInventoryItemsSearchSource> moneyWorkbenches, InventoryItemDescription item, int amount, InventoryItemsSearchResult searchResult)
		{
			return 0;
		}

		private static int SearchItemInCharacterLaunderings(IReadOnlyList<CharacterLaunderingInventoryItemsSearchSource> characterLaunderings, InventoryItemDescription item, int amount, InventoryItemsSearchResult searchResult)
		{
			return 0;
		}
	}
}

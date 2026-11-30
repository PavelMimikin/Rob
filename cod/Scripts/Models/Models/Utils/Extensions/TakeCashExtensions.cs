using Models.Models.Cash;
using Models.Models.InventoryModel;
using Models.References.Inventory;

namespace Models.Utils.Extensions
{
	public static class TakeCashExtensions
	{
		private static readonly InventoryItemDescription _cashItem;

		private static readonly SmallItemSlotsSearchResult _smallItemSlotsSearchResult;

		public static int GetCargoExchangerAmountToTake(int amount)
		{
			return 0;
		}

		public static int GetMoneyWorkbenchAmountToTake(int amount)
		{
			return 0;
		}

		public static int GetSettlementCashAmountToTake(int amount)
		{
			return 0;
		}

		public static int GetCashLootNodeAmountToTake(int amount)
		{
			return 0;
		}

		public static int GetCharacterLaunderingAmountToTake(int amount)
		{
			return 0;
		}

		public static bool CheckInventoryHasPlaceForCash(int amount, IInventoryModel inventoryModel)
		{
			return false;
		}

		public static bool TryFindInventorySlotsForCash(int amount, IInventoryModel inventoryModel, out SmallItemSlotsSearchResult smallItemSlotsSearchResult)
		{
			smallItemSlotsSearchResult = null;
			return false;
		}

		public static void AddCashItems(IInventoryModel inventoryModel, SmallItemSlotsSearchResult searchResult)
		{
		}
	}
}

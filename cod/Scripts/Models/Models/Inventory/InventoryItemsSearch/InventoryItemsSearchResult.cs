using System.Collections.Generic;
using Models.Models.CharacterLaundering;
using Models.Models.InventorySlotModel;
using Models.Models.LaunderingRules;
using Models.Models.MoneyWorkbenchModel;

namespace Models.Inventory.InventoryItemsSearch
{
	public class InventoryItemsSearchResult
	{
		public Dictionary<IInventorySlotModel, int> InventorySourceSlotToIndex;

		public IInventorySlotModel[] InventorySourceSlot;

		public int[] InventorySourceEntityId;

		public int[] InventorySourceItemAmount;

		public Dictionary<IMoneyWorkbenchModel, int> MoneyWorkbenchSourceToIndex;

		public IMoneyWorkbenchModel[] MoneyWorkbenchSource;

		public LaunderingState[] MoneyWorkbenchSourceState;

		public int[] MoneyWorkbenchSourceDirtyCashAmount;

		public Dictionary<CharacterLaunderingModel, int> CharacterLaunderingSourceToIndex;

		public CharacterLaunderingModel[] CharacterLaunderingSource;

		public LaunderingState[] CharacterLaunderingSourceState;

		public int[] CharacterLaunderingSourceDirtyCashAmount;

		public InventoryItemsSearchResult(int inventorySourceCapacity = 16, int moneyWorkbenchCapacity = 1, int characterLaunderingCapacity = 1)
		{
		}

		public void Clear()
		{
		}

		public void AddInventorySource(IInventorySlotModel inventorySourceSlot, int inventorySourceEntityId, int itemAmount)
		{
		}

		public void AddMoneyWorkbenchSource(IMoneyWorkbenchModel moneyWorkbenchSource, LaunderingState state, int dirtyCashAmount)
		{
		}

		public void AddCharacterLaunderingSource(CharacterLaunderingModel characterLaunderingSource, LaunderingState state, int dirtyCashAmount)
		{
		}
	}
}

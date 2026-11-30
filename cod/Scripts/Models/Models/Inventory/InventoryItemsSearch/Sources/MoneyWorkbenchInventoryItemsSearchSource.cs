using System.Runtime.CompilerServices;
using Models.Models.LaunderingRules;
using Models.Models.MoneyWorkbenchModel;

namespace Models.Inventory.InventoryItemsSearch.Sources
{
	[IsReadOnly]
	public struct MoneyWorkbenchInventoryItemsSearchSource
	{
		public readonly IMoneyWorkbenchModel MoneyWorkbench;

		public readonly LaunderingState State;

		public MoneyWorkbenchInventoryItemsSearchSource(IMoneyWorkbenchModel moneyWorkbench, LaunderingState state)
		{
			MoneyWorkbench = null;
			State = default(LaunderingState);
		}
	}
}

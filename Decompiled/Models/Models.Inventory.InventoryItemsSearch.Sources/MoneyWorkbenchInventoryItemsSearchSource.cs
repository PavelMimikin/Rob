using Models.Models.LaunderingRules;
using Models.Models.MoneyWorkbenchModel;

namespace Models.Inventory.InventoryItemsSearch.Sources;

public readonly struct MoneyWorkbenchInventoryItemsSearchSource(IMoneyWorkbenchModel moneyWorkbench, LaunderingState state)
{
	public readonly IMoneyWorkbenchModel MoneyWorkbench = null;

	public readonly LaunderingState State = default;
}

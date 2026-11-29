using Models.Models.CharacterLaundering;
using Models.Models.LaunderingRules;

namespace Models.Inventory.InventoryItemsSearch.Sources;

public readonly struct CharacterLaunderingInventoryItemsSearchSource(CharacterLaunderingModel characterLaundering, LaunderingState state)
{
	public readonly CharacterLaunderingModel CharacterLaundering = null;

	public readonly LaunderingState State = default;
}

using System.Runtime.CompilerServices;
using Models.Models.CharacterLaundering;
using Models.Models.LaunderingRules;

namespace Models.Inventory.InventoryItemsSearch.Sources
{
	[IsReadOnly]
	public struct CharacterLaunderingInventoryItemsSearchSource
	{
		public readonly CharacterLaunderingModel CharacterLaundering;

		public readonly LaunderingState State;

		public CharacterLaunderingInventoryItemsSearchSource(CharacterLaunderingModel characterLaundering, LaunderingState state)
		{
			CharacterLaundering = null;
			State = default(LaunderingState);
		}
	}
}

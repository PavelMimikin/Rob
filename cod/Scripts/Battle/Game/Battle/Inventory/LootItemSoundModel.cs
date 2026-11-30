using System.Collections.Generic;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public class LootItemSoundModel
	{
		private readonly List<InventoryItemDescription> _dropItems;

		public bool ReceivedLootRarity { get; set; }

		public IReadOnlyList<InventoryItemDescription> DropItems
		{
			get
			{
				return null;
			}
		}

		public void AddAllLoot(IEnumerable<IItemMoveContext> itemMoveContexts)
		{
		}

		public void AddDrop(IItemMoveContext itemMoveContext)
		{
		}

		public void ClearDrop()
		{
		}
	}
}

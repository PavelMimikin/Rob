using Models.References.Inventory;

namespace Game.Battle.Inventory.ConsumableItem
{
	public class ConsumableItemSoundModel
	{
		public InventoryItemDescription UseItem { get; private set; }

		public bool HasUseItem
		{
			get
			{
				return false;
			}
		}

		public void Set(InventoryItemDescription item)
		{
		}

		public void Clear()
		{
		}
	}
}

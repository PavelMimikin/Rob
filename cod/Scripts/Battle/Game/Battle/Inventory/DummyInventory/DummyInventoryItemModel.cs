using Models.Models.InventoryItemModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory.DummyInventory
{
	public class DummyInventoryItemModel : IInventoryItemModel
	{
		public InventoryItemDescription Value { get; set; }

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}
	}
}

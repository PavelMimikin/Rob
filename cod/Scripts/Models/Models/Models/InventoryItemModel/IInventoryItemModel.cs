using Models.References.Inventory;

namespace Models.Models.InventoryItemModel
{
	public interface IInventoryItemModel
	{
		InventoryItemDescription Value { get; set; }

		bool IsEmpty { get; }
	}
}

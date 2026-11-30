using Models.Models.InventoryItemModel;
using Models.Models.InventoryStackModel;
using Models.References.Inventory;

namespace Models.Models.PocketSlotModel
{
	public interface IPocketSlotModel
	{
		PocketSlotDescription Description { get; }

		IInventoryItemModel ItemModel { get; }

		IInventoryStackModel StackModel { get; }

		void Set(InventoryItemDescription item, int count);

		void Unset();
	}
}

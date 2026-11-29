using Models.Data;
using Models.References.Inventory;

namespace Models.Models.InventoryItemModel;

public class InventorySlotItemModel : IInventoryItemModel
{
	private readonly InventorySlotData _data;

	public InventoryItemDescription Value
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool IsEmpty => false;

	public InventorySlotItemModel(InventorySlotData data)
	{
	}
}

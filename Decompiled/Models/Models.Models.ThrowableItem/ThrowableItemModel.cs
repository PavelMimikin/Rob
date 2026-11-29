using Models.Models.InventoryItemModel;
using Models.References.Inventory;

namespace Models.Models.ThrowableItem;

public class ThrowableItemModel
{
	private readonly IInventoryItemModel _itemInHands;

	public bool HasValue => false;

	public ThrowableItemDescription Value => null;

	public ThrowableItemModel(IInventoryItemModel itemInHands)
	{
	}
}

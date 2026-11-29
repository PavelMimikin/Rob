using Models.Models.InventoryItemModel;
using Models.References.Inventory;

namespace Models.Models.UsableItem;

public class UsableItemModel
{
	private readonly IInventoryItemModel _itemInHands;

	public bool HasValue => false;

	public UsableItemDescription Value => null;

	public UsableItemModel(IInventoryItemModel itemInHands)
	{
	}
}

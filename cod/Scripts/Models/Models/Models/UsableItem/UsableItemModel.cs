using Models.Models.InventoryItemModel;
using Models.References.Inventory;

namespace Models.Models.UsableItem
{
	public class UsableItemModel
	{
		private readonly IInventoryItemModel _itemInHands;

		public bool HasValue
		{
			get
			{
				return false;
			}
		}

		public UsableItemDescription Value
		{
			get
			{
				return null;
			}
		}

		public UsableItemModel(IInventoryItemModel itemInHands)
		{
		}
	}
}

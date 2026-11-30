using Models.Models.InventoryItemModel;
using Models.References.Inventory;

namespace Models.Models.ThrowableItem
{
	public class ThrowableItemModel
	{
		private readonly IInventoryItemModel _itemInHands;

		public bool HasValue
		{
			get
			{
				return false;
			}
		}

		public ThrowableItemDescription Value
		{
			get
			{
				return null;
			}
		}

		public ThrowableItemModel(IInventoryItemModel itemInHands)
		{
		}
	}
}

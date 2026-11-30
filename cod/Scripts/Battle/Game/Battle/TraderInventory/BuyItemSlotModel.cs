using Models.References.Inventory;
using Models.References.Realm;

namespace Game.Battle.TraderInventory
{
	public class BuyItemSlotModel
	{
		private TierDescription _tier;

		public InventoryItemDescription BuyItem { get; private set; }

		public int BuyItemIndex { get; private set; }

		public bool TryGetTier(out TierDescription tier)
		{
			tier = null;
			return false;
		}

		public void SetBuyItem(InventoryItemDescription buyItem, int buyItemIndex, TierDescription tier)
		{
		}

		public void ClearBuyItem()
		{
		}
	}
}

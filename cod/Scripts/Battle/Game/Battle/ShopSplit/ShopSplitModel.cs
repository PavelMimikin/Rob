using System;
using Game.Battle.Inventory;
using Models.References.Inventory;
using Models.References.Trader;

namespace Game.Battle.ShopSplit
{
	public class ShopSplitModel
	{
		public enum Intentions
		{
			Close = 0,
			Open = 1
		}

		public Intentions Intention { get; private set; }

		public int Count { get; private set; }

		public int Cost { get; private set; }

		public IItemMoveContext ToContext { get; private set; }

		public InventoryItemDescription BuyItem { get; private set; }

		public TraderInventoryDescription TraderInventory { get; private set; }

		public int CostPerItem { get; private set; }

		public int MaxCount { get; private set; }

		public Action OnBuy { get; private set; }

		public void SetOpen(IItemMoveContext to, InventoryItemDescription buyItem, TraderInventoryDescription traderInventory, int costPerItem, int maxCount, Action onBuy)
		{
		}

		public void SetClose()
		{
		}

		public void SetCount(int count)
		{
		}

		private void UpdateCost()
		{
		}
	}
}

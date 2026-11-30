namespace Game.Battle.Inventory
{
	public class ItemSplitModel
	{
		public enum SplitIntention
		{
			Close = 0,
			Open = 1,
			Auto = 2
		}

		public SplitIntention Intention { get; private set; }

		public int Count { get; set; }

		public IItemMoveContext ToContext { get; private set; }

		public IItemMoveContext FromContext { get; private set; }

		public void SetOpen(IItemMoveContext from, IItemMoveContext to)
		{
		}

		public void SetAuto(IItemMoveContext from, IItemMoveContext to)
		{
		}

		public void SetClose()
		{
		}
	}
}

namespace Game.Battle.Inventory
{
	public class ItemMoveModel
	{
		public bool HasNewInput
		{
			get
			{
				return false;
			}
		}

		public IItemAction NewInput { get; set; }

		public void Clear()
		{
		}
	}
}

namespace Game.Battle.Inventory
{
	public class UseItemModel
	{
		public bool HasNewInput
		{
			get
			{
				return false;
			}
		}

		public IUseItemAction NewInput { get; set; }

		public void Clear()
		{
		}
	}
}

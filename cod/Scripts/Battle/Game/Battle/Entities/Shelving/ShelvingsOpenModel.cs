namespace Game.Battle.Entities.Shelving
{
	public class ShelvingsOpenModel
	{
		public int EntityId { get; set; }

		public bool NeedOpen { get; set; }

		public bool NeedClose { get; set; }

		public void Clear()
		{
		}
	}
}

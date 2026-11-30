namespace Game.Battle.EntityModel.Player
{
	public class HitMarkerModel
	{
		public bool HasShot { get; private set; }

		public bool IsHead { get; private set; }

		public bool IsArmor { get; private set; }

		public void Set(bool isHead, bool isArmor)
		{
		}

		public void Clear()
		{
		}
	}
}

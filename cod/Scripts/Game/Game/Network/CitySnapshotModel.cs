namespace Game.Network
{
	public class CitySnapshotModel
	{
		public bool IsLoaded { get; private set; }

		public byte[] Bytes { get; private set; }

		public void Set(byte[] bytes)
		{
		}

		public void Reset()
		{
		}
	}
}

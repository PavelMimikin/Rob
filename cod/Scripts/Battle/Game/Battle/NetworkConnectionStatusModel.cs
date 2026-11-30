namespace Game.Battle
{
	public class NetworkConnectionStatusModel
	{
		public float LostPacket { get; set; }

		public float LostInput { get; set; }

		public long Ping { get; set; }

		public bool HasConnection { get; set; }
	}
}

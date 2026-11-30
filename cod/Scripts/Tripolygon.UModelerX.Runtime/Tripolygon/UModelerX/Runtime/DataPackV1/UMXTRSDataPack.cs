using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct UMXTRSDataPack
	{
		[Key(0)]
		public Vector3 position;

		[Key(1)]
		public Quaternion rotation;

		[Key(2)]
		public Vector3 scale;

		public void Serialize(UMXTRS umxTRSData)
		{
		}

		public void Deserialize(ref UMXTRS umxTRSData)
		{
		}
	}
}

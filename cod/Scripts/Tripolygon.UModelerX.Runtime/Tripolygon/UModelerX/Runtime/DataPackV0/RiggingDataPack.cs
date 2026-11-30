using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct RiggingDataPack
	{
		[Key(0)]
		public UMXTRSDataPack[] allBonesPoseTRS;

		[Key(1)]
		public PathDataPack[] allBonesPoseName;

		[Key(2)]
		public PathDataPack rootBoneName;

		[Key(3)]
		public RiggingExtraDataPack[] allRiggingExtraData;

		public void Serialize(RiggingData riggingData)
		{
		}

		internal void Deserialize(RiggingData riggingData)
		{
		}
	}
}

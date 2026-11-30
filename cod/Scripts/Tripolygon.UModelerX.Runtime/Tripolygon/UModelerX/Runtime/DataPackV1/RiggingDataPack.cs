using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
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

		[Key(4)]
		public PathDataPack skinnedMeshRendererRootBoneName;

		[Key(5)]
		public RiggingAvatarDataPack riggingAvatarData;

		[Key(6)]
		public UMXTRSDataPack[] allBonesPoseLocalTRS;

		public void Serialize(RiggingData riggingData)
		{
		}

		internal void Deserialize(RiggingData riggingData)
		{
		}
	}
}

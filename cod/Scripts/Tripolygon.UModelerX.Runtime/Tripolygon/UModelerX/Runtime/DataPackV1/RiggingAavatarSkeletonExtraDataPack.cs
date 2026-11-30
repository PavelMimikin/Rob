using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public class RiggingAavatarSkeletonExtraDataPack : IRiggingBoneExtraDataPack
	{
		[Key(0)]
		public UMXTRSDataPack avatarSkeletonTRS;

		[IgnoreMember]
		public Type DataType
		{
			get
			{
				return null;
			}
		}

		public void Serialize(IRiggingBoneExtraData boneExtraData)
		{
		}

		public void Deserialize(ref IRiggingBoneExtraData boneExtraData)
		{
		}
	}
}

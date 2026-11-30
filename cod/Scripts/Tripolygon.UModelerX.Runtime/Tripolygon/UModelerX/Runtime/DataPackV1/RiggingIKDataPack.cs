using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public class RiggingIKDataPack : IRiggingBoneExtraDataPack
	{
		[Key(0)]
		public bool IsIKTarget;

		[Key(1)]
		public Vector3 PolePosition;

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

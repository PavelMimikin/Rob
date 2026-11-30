using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public class RiggingAavatarHumanBoneExtraDataPack : IRiggingBoneExtraDataPack
	{
		[Key(0)]
		public int avatarHumanBoneIndex;

		[Key(1)]
		public Vector3 Min;

		[Key(2)]
		public Vector3 Max;

		[Key(3)]
		public Vector3 Center;

		[Key(4)]
		public float AxisLength;

		[Key(5)]
		public bool UseDefaultValues;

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

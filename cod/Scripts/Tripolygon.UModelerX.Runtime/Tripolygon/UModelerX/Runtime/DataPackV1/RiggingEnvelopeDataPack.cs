using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public class RiggingEnvelopeDataPack : IRiggingBoneExtraDataPack
	{
		[Key(0)]
		public bool IsEnable;

		[Key(1)]
		public Vector3 startPosition;

		[Key(2)]
		public Vector3 endPosition;

		[Key(3)]
		public float startRadius;

		[Key(4)]
		public float endRadius;

		[Key(5)]
		public float startInnerRadius;

		[Key(6)]
		public float endInnerRadius;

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

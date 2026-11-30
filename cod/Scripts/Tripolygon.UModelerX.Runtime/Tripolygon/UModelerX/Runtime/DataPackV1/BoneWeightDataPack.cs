using Tripolygon.UModelerX.Runtime.MessagePack;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct BoneWeightDataPack
	{
		[Key(0)]
		public int[] boneIndex;

		[Key(1)]
		public float[] boneWeight;

		public void Serialize(BoneWeight boneWeight)
		{
		}

		public void Deserialize(ref BoneWeight boneWeight)
		{
		}

		public void Serialize(BoneWeight1[] boneWeight)
		{
		}
	}
}

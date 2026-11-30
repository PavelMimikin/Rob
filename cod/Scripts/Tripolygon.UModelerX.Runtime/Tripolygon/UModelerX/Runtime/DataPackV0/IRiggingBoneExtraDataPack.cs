using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[Union(0, typeof(RiggingEnvelopeDataPack))]
	[Union(1, typeof(RiggingAutoWeightDataPack))]
	[Union(2, typeof(RiggingIKDataPack))]
	[Union(3, typeof(RiggingPoseDataPack))]
	public interface IRiggingBoneExtraDataPack
	{
		Type DataType { get; }

		void Deserialize(ref IRiggingBoneExtraData boneExtraData);
	}
}

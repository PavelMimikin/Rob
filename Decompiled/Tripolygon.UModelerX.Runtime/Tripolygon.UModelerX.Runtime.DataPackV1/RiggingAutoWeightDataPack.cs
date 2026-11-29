using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(false)]
public class RiggingAutoWeightDataPack : IRiggingBoneExtraDataPack
{
	[Key(0)]
	public bool IsExclude;

	[IgnoreMember]
	public Type DataType => null;

	public void Serialize(IRiggingBoneExtraData boneExtraData)
	{
	}

	public void Deserialize(ref IRiggingBoneExtraData boneExtraData)
	{
	}
}

using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(false)]
public class RadialArrayModifierDataPack : UMXModifierDataPack
{
	[Key(4)]
	public RadialArrayModifier.ERotateAxis rotateAxis;

	[Key(5)]
	public LengthType lengthType;

	[Key(6)]
	public int batchCount;

	[Key(7)]
	public float offset;

	[Key(8)]
	public float angle;

	[Key(9)]
	public Nullable normalizedDirection;

	[IgnoreMember]
	public override Type ModifierType => null;

	public override void Serialize(OperatorModifier operatorModifier)
	{
	}

	public override void Deserialize(OperatorModifier modifier)
	{
	}
}

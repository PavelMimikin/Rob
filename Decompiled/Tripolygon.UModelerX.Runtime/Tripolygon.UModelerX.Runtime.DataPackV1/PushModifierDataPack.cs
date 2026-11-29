using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(false)]
public class PushModifierDataPack : UMXModifierDataPack
{
	[Key(4)]
	public float pushSize;

	[IgnoreMember]
	public override Type ModifierType => null;

	public override void Serialize(OperatorModifier operatorModifier)
	{
	}

	public override void Deserialize(OperatorModifier modifier)
	{
	}
}

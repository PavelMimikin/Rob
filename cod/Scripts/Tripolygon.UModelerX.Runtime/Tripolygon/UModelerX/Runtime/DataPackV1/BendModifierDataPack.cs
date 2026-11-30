using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public class BendModifierDataPack : UMXModifierDataPack
	{
		[Key(4)]
		public float Angle;

		[Key(5)]
		public float Direction;

		[Key(6)]
		public BendModifier.EBendAxis BendAxis;

		[Key(7)]
		public bool LimitEffect;

		[Key(8)]
		public float UpperLimit;

		[Key(9)]
		public float LowerLimit;

		[Key(10)]
		public Vector3 Pivot;

		[IgnoreMember]
		public override Type ModifierType
		{
			get
			{
				return null;
			}
		}

		public override void Serialize(OperatorModifier operatorModifier)
		{
		}

		public override void Deserialize(OperatorModifier modifier)
		{
		}
	}
}

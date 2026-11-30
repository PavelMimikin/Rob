using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct BendModifierDataPack : UMXModifierDataPack
	{
		[Key(0)]
		public float Angle;

		[Key(1)]
		public float Direction;

		[Key(2)]
		public BendModifier.EBendAxis BendAxis;

		[Key(3)]
		public bool LimitEffect;

		[Key(4)]
		public float UpperLimit;

		[Key(5)]
		public float LowerLimit;

		[Key(6)]
		public Vector3 Pivot;

		[IgnoreMember]
		public Type ModifierType
		{
			get
			{
				return null;
			}
		}

		public void Serialize(BendModifier modifier)
		{
		}

		public void Deserialize(UMXModifier modifier)
		{
		}
	}
}

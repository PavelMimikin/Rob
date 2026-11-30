using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public class LinearArrayModifierDataPack : UMXModifierDataPack
	{
		[Key(4)]
		public LengthType lengthType;

		[Key(5)]
		public int batchCount;

		[Key(6)]
		public Vector3 direction;

		[Key(7)]
		public float length;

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

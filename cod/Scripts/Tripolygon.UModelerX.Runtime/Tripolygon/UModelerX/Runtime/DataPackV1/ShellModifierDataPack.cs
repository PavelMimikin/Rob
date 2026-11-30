using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public class ShellModifierDataPack : UMXModifierDataPack
	{
		[Key(4)]
		public float innerAmount;

		[Key(5)]
		public float outerAmount;

		[Key(6)]
		public int segments;

		[Key(7)]
		public bool previewOverlay;

		[Key(8)]
		public bool evenThickness;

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

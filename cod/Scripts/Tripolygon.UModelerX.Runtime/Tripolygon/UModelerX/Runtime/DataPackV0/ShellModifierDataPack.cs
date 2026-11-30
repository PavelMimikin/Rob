using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct ShellModifierDataPack : UMXModifierDataPack
	{
		[Key(0)]
		public float innerAmount;

		[Key(1)]
		public float outerAmount;

		[Key(2)]
		public int segments;

		[Key(3)]
		public bool previewOverlay;

		[IgnoreMember]
		public Type ModifierType
		{
			get
			{
				return null;
			}
		}

		public void Serialize(ShellModifier modifier)
		{
		}

		public void Deserialize(UMXModifier modifier)
		{
		}
	}
}

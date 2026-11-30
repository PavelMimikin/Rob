using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct PushModifierDataPack : UMXModifierDataPack
	{
		[Key(0)]
		public float pushSize;

		[IgnoreMember]
		public Type ModifierType
		{
			get
			{
				return null;
			}
		}

		public void Serialize(PushModifier modifier)
		{
		}

		public void Deserialize(UMXModifier modifier)
		{
		}
	}
}

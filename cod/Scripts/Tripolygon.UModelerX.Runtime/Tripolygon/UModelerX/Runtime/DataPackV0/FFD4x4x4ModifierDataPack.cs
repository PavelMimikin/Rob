using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct FFD4x4x4ModifierDataPack : UMXModifierDataPack
	{
		[Key(0)]
		public FFDModifierPropertiesDataPack properties;

		[IgnoreMember]
		public Type ModifierType
		{
			get
			{
				return null;
			}
		}

		public void Serialize(FFD4x4x4Modifier modifier)
		{
		}

		public void Deserialize(UMXModifier modifier)
		{
		}
	}
}

using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct FFD2x2x2ModifierDataPack : UMXModifierDataPack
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

		public void Serialize(FFD2x2x2Modifier modifier)
		{
		}

		public void Deserialize(UMXModifier modifier)
		{
		}
	}
}

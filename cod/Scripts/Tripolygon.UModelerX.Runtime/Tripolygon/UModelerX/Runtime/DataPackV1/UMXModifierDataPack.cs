using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[Union(0, typeof(BendModifierDataPack))]
	[Union(1, typeof(FFD2x2x2ModifierDataPack))]
	[Union(2, typeof(FFD3x3x3ModifierDataPack))]
	[Union(3, typeof(FFD4x4x4ModifierDataPack))]
	[Union(4, typeof(MirrorModifierDataPack))]
	[Union(5, typeof(PushModifierDataPack))]
	[Union(6, typeof(ShellModifierDataPack))]
	[Union(7, typeof(SubdivideModifierDataPack))]
	[Union(8, typeof(DecimateModifierDataPack))]
	[Union(9, typeof(LinearArrayModifierDataPack))]
	[Union(10, typeof(RadialArrayModifierDataPack))]
	[MessagePackObject(false)]
	public abstract class UMXModifierDataPack
	{
		[Key(0)]
		public bool IsEnabled { get; set; }

		[Key(1)]
		public bool IsObjectMode { get; set; }

		[Key(2)]
		public string BuildVersion { get; set; }

		[Key(3)]
		public string InBuildVersion { get; set; }

		[Key(100)]
		public string Name { get; set; }

		public abstract Type ModifierType { get; }

		public virtual void Deserialize(OperatorModifier operatorModifier)
		{
		}

		public virtual void Serialize(OperatorModifier operatorModifier)
		{
		}
	}
}

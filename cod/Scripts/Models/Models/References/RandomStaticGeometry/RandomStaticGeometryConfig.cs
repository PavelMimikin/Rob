using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.RandomStaticGeometry
{
	[BinarySerializable]
	public class RandomStaticGeometryConfig
	{
		[CompilerGenerated]
		private readonly bool _003CForceMaxColliders_003Ek__BackingField;

		public bool ForceMaxColliders
		{
			[CompilerGenerated]
			get
			{
				return _003CForceMaxColliders_003Ek__BackingField;
			}
		}

		public RandomStaticGeometryConfig(bool forceMaxColliders)
		{
		}
	}
}

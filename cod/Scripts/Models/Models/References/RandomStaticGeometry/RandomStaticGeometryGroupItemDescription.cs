using System.Runtime.CompilerServices;
using Models.References.Colliders;
using References.Attributes;

namespace Models.References.RandomStaticGeometry
{
	[BinarySerializable]
	public class RandomStaticGeometryGroupItemDescription
	{
		[CompilerGenerated]
		private readonly int _003CWeight_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CollidersDescription _003CColliders_003Ek__BackingField;

		public int Weight
		{
			[CompilerGenerated]
			get
			{
				return _003CWeight_003Ek__BackingField;
			}
		}

		public CollidersDescription Colliders
		{
			[CompilerGenerated]
			get
			{
				return _003CColliders_003Ek__BackingField;
			}
		}

		public RandomStaticGeometryGroupItemDescription(int weight, CollidersDescription colliders)
		{
		}
	}
}

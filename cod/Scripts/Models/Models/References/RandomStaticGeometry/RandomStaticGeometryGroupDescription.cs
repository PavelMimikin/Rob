using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.RandomStaticGeometry
{
	[BinarySerializable]
	public class RandomStaticGeometryGroupDescription
	{
		[CompilerGenerated]
		private readonly RandomStaticGeometryGroupItemDescription[] _003CItems_003Ek__BackingField;

		public RandomStaticGeometryGroupItemDescription[] Items
		{
			[CompilerGenerated]
			get
			{
				return _003CItems_003Ek__BackingField;
			}
		}

		public RandomStaticGeometryGroupDescription(RandomStaticGeometryGroupItemDescription[] items)
		{
		}
	}
}

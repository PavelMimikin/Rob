using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.RandomStaticGeometry
{
	[BinarySerializable]
	public class LocationRandomStaticGeometryDescription
	{
		[CompilerGenerated]
		private readonly RandomStaticGeometryGroupDescription[] _003CGroups_003Ek__BackingField;

		public RandomStaticGeometryGroupDescription[] Groups
		{
			[CompilerGenerated]
			get
			{
				return _003CGroups_003Ek__BackingField;
			}
		}

		public LocationRandomStaticGeometryDescription(RandomStaticGeometryGroupDescription[] groups)
		{
		}
	}
}

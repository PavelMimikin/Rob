using References.Attributes;

namespace Models.References.RandomStaticGeometry;

[BinarySerializable]
public class LocationRandomStaticGeometryDescription
{
	public RandomStaticGeometryGroupDescription[] Groups { get; }

	public LocationRandomStaticGeometryDescription(RandomStaticGeometryGroupDescription[] groups)
	{
	}
}

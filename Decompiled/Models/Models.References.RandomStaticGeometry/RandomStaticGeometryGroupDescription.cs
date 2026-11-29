using References.Attributes;

namespace Models.References.RandomStaticGeometry;

[BinarySerializable]
public class RandomStaticGeometryGroupDescription
{
	public RandomStaticGeometryGroupItemDescription[] Items { get; }

	public RandomStaticGeometryGroupDescription(RandomStaticGeometryGroupItemDescription[] items)
	{
	}
}

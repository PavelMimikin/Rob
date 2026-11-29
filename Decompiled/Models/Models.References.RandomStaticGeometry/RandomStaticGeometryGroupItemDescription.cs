using Models.References.Colliders;
using References.Attributes;

namespace Models.References.RandomStaticGeometry;

[BinarySerializable]
public class RandomStaticGeometryGroupItemDescription
{
	public int Weight { get; }

	public CollidersDescription Colliders { get; }

	public RandomStaticGeometryGroupItemDescription(int weight, CollidersDescription colliders)
	{
	}
}

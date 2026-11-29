using References.Attributes;

namespace Models.References.RandomStaticGeometry;

[BinarySerializable]
public class RandomStaticGeometryConfig
{
	public bool ForceMaxColliders { get; }

	public RandomStaticGeometryConfig(bool forceMaxColliders)
	{
	}
}

using Models.References.Colliders;
using References.Attributes;

namespace Models.References.Water;

[BinarySerializable]
public class WaterZoneDescription
{
	public CollidersDescription Colliders { get; }

	public float SurfacePlaneDistance { get; }

	public bool IsDecorative { get; }

	public WaterZoneDescription(CollidersDescription colliders, float surfacePlaneDistance, bool isDecorative)
	{
	}
}

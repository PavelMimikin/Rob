using References.Attributes;

namespace Models.References.Location;

[BinarySerializable]
public class LocationBorderExitDescription
{
	public float CenterPositionX { get; }

	public float CenterPositionZ { get; }

	public float SizeX { get; }

	public float SizeZ { get; }

	public float HalfSizeX { get; }

	public float HalfSizeZ { get; }

	public float MinX { get; }

	public float MaxX { get; }

	public float MinZ { get; }

	public float MaxZ { get; }

	public LocationBorderExitDescription(float centerPositionX, float centerPositionZ, float sizeX, float sizeZ)
	{
	}
}

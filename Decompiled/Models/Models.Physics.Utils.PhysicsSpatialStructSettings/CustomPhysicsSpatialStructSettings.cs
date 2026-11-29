namespace Models.Physics.Utils.PhysicsSpatialStructSettings;

public class CustomPhysicsSpatialStructSettings : IPhysicsSpatialStructSettings
{
	public float StartX { get; }

	public float StartY { get; }

	public float StartZ { get; }

	public float SizeX { get; }

	public float SizeY { get; }

	public float SizeZ { get; }

	public float RegularGridNodeSize { get; }

	public CustomPhysicsSpatialStructSettings(float startX, float startY, float startZ, float sizeX, float sizeY, float sizeZ, float regularGridNodeSize)
	{
	}
}

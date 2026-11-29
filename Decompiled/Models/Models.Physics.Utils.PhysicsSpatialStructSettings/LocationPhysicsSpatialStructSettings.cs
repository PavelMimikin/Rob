using Models.References.Location;

namespace Models.Physics.Utils.PhysicsSpatialStructSettings;

public class LocationPhysicsSpatialStructSettings : IPhysicsSpatialStructSettings
{
	public float StartX { get; }

	public float StartY { get; }

	public float StartZ { get; }

	public float SizeX { get; }

	public float SizeY { get; }

	public float SizeZ { get; }

	public float RegularGridNodeSize { get; }

	public LocationPhysicsSpatialStructSettings(LocationDescription location)
	{
	}
}

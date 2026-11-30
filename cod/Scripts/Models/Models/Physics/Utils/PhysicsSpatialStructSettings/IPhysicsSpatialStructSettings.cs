namespace Models.Physics.Utils.PhysicsSpatialStructSettings
{
	public interface IPhysicsSpatialStructSettings
	{
		float StartX { get; }

		float StartY { get; }

		float StartZ { get; }

		float SizeX { get; }

		float SizeY { get; }

		float SizeZ { get; }

		float RegularGridNodeSize { get; }
	}
}

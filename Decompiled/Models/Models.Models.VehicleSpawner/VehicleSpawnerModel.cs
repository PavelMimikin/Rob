using System.Collections.Generic;
using System.Numerics;
using Models.Models.VehicleSpawnerPoints;
using Models.References.Location;
using Models.References.Vehicle;

namespace Models.Models.VehicleSpawner;

public class VehicleSpawnerModel
{
	public int EntityId { get; }

	public VehicleTypeDescription VehicleType { get; }

	public Vector3 Position { get; }

	public VehicleSpawnerPointsModel VehicleSpawnerPoints { get; }

	public VehicleSpawnerModel(int entityId, VehicleTypeDescription vehicleType, Vector3 position, IReadOnlyList<OrientedPoint> pointsTransforms)
	{
	}
}

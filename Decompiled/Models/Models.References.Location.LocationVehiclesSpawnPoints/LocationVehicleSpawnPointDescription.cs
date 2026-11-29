using System;
using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.Location.LocationVehiclesSpawnPoints;

[BinarySerializable]
public class LocationVehicleSpawnPointDescription
{
	public int EntityId { get; }

	public Func<VehicleSpawnPointDescription> DescriptionFunc { get; }

	public VehicleSpawnPointDescription Description => null;

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public IReadOnlyList<OrientedPoint> Slots { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; }

	public LocationVehicleSpawnPointDescription(int entityId, Func<VehicleSpawnPointDescription> descriptionFunc, Vector3 position, Quaternion orientation, IReadOnlyList<OrientedPoint> slots, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
	{
	}

	public static LocationVehicleSpawnPointDescription New(int entityId, VehicleSpawnPointDescription description, Vector3 position, Quaternion orientation, IReadOnlyList<OrientedPoint> slots, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
	{
		return null;
	}
}

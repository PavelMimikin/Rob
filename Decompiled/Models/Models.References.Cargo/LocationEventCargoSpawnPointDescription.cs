using System;
using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Cargo;

[BinarySerializable]
public class LocationEventCargoSpawnPointDescription : MyEnumItem
{
	public int EntityId { get; }

	public Vector3 Position { get; }

	public Vector3 Rotation { get; set; }

	public Func<CargoDescription> CargoDescriptionFunc { get; }

	public CargoDescription CargoDescription => null;

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; }

	public Vector3 InteractionPoint { get; }

	public LocationEventCargoSpawnPointDescription(string id, int index, int entityId, Vector3 position, Vector3 rotation, Func<CargoDescription> cargoDescriptionFunc, Vector3 interactionPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
		: base(null, 0)
	{
	}

	public static LocationEventCargoSpawnPointDescription New(string id, int index, int entityId, Vector3 position, Vector3 rotation, CargoDescription cargoDescription, Vector3 interactionPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
	{
		return null;
	}
}

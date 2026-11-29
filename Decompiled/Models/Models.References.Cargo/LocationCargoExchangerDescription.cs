using System;
using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Cargo;

[BinarySerializable]
public class LocationCargoExchangerDescription : MyEnumItem
{
	public int EntityId { get; }

	public Func<CargoExchangerDescription> CargoExchangerDescriptionFunc { get; }

	public CargoExchangerDescription CargoExchangerDescription => null;

	public Vector3 InteractPoint { get; }

	public Vector3 Position { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; }

	public InteractDescription InteractDescription { get; }

	public LocationCargoExchangerDescription(string id, int index, int entityId, Func<CargoExchangerDescription> cargoExchangerDescriptionFunc, Vector3 position, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription)
		: base(null, 0)
	{
	}

	public static LocationCargoExchangerDescription New(string id, int index, int entityId, CargoExchangerDescription cargoExchangerDescription, Vector3 position, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription)
	{
		return null;
	}
}

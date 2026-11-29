using System;
using System.Collections.Generic;
using System.Numerics;
using Framework.Core.Identified;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.CargoSeller;

[BinarySerializable]
public class LocationCargoSellerDescription : Identified
{
	public int EntityId { get; }

	public Func<CargoSellerDescription> CargoSellerDescriptionFunc { get; }

	public CargoSellerDescription CargoSellerDescription => null;

	public Vector3 Position { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; }

	public LocationCargoSellerDescription(string id, int entityId, Func<CargoSellerDescription> cargoSellerDescriptionFunc, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
		: base(null)
	{
	}

	public static LocationCargoSellerDescription New(string id, int entityId, CargoSellerDescription cargoSellerDescription, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
	{
		return null;
	}
}

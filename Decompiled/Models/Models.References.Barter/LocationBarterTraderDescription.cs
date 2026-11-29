using System;
using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Barter;

[BinarySerializable]
public class LocationBarterTraderDescription : MyEnumItem
{
	public int EntityId { get; }

	public Func<BarterTraderDescription> DescriptionFunc { get; }

	public BarterTraderDescription Description => null;

	public Vector3 Position { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies { get; }

	public LocationBarterTraderDescription(string id, int index, int entityId, Func<BarterTraderDescription> descriptionFunc, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreRigidBodies)
		: base(null, 0)
	{
	}

	public static LocationBarterTraderDescription New(string id, int index, int entityId, BarterTraderDescription description, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreRigidBodies)
	{
		return null;
	}
}

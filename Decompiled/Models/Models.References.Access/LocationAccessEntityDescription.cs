using System;
using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Access;

[BinarySerializable]
public class LocationAccessEntityDescription : MyEnumItem
{
	public int EntityId { get; }

	public Vector3 Position { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public Func<AccessEntityDescription> DescriptionFunc { get; }

	public AccessEntityDescription Description => null;

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; }

	public HashSet<PhysicsBodyId> AccessGrantedIgnoreStaticBodies { get; }

	public LocationAccessEntityDescription(string id, int index, int entityId, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, Func<AccessEntityDescription> descriptionFunc, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, HashSet<PhysicsBodyId> accessGrantedIgnoreStaticBodies)
		: base(null, 0)
	{
	}

	public static LocationAccessEntityDescription New(string id, int index, int entityId, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, AccessEntityDescription description, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, HashSet<PhysicsBodyId> accessGrantedIgnoreStaticBodies)
	{
		return null;
	}
}

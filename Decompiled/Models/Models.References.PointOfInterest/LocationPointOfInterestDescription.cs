using System;
using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Battle;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.PointOfInterest;

[BinarySerializable]
public class LocationPointOfInterestDescription : MyEnumItem
{
	public int EntityId { get; }

	public Func<PointOfInterestDescription> PointOfInterestDescriptionFunc { get; }

	public PointOfInterestDescription PointOfInterestDescription => null;

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public Vector3 InteractPoint { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; }

	public InteractDescription InteractDescription { get; }

	public Lazy<HashSet<PlayerRoleDescription>> AvailableForUseRolesLazy { get; }

	public HashSet<PlayerRoleDescription> AvailableForUseRoles => null;

	public LocationPointOfInterestDescription(string id, int index, int entityId, Func<PointOfInterestDescription> pointOfInterestDescriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, Lazy<HashSet<PlayerRoleDescription>> availableForUseRolesLazy)
		: base(null, 0)
	{
	}

	public static LocationPointOfInterestDescription New(string id, int index, int entityId, PointOfInterestDescription pointOfInterestDescription, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, HashSet<PlayerRoleDescription> availableForUseRoles)
	{
		return null;
	}
}

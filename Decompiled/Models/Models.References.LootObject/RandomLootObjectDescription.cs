using System;
using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Battle;
using Models.References.Interact;
using Models.References.SecurityAlarm;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.LootObject;

[BinarySerializable]
public class RandomLootObjectDescription : MyEnumItem
{
	public int EntityId { get; }

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public Vector3 InteractPoint { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; }

	public InteractDescription InteractDescription { get; }

	public Func<LocationSecurityAlarmDescription> SecurityAlarmDescriptionFunc { get; }

	public LocationSecurityAlarmDescription SecurityAlarmDescription => null;

	public Lazy<HashSet<PlayerRoleDescription>> AvailableForUseRolesLazy { get; }

	public HashSet<PlayerRoleDescription> AvailableForUseRoles => null;

	public RandomLootObjectDescription(string id, int index, int entityId, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc)
		: base(null, 0)
	{
	}

	private RandomLootObjectDescription(string id, int index, int entityId, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc, Lazy<HashSet<PlayerRoleDescription>> availableForUseRolesLazy)
		: base(null, 0)
	{
	}

	public static RandomLootObjectDescription New(string id, int index, int entityId, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, LocationSecurityAlarmDescription securityAlarmDescription, HashSet<PlayerRoleDescription> availableForUseRoles = null)
	{
		return null;
	}
}

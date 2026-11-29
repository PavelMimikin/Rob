using System;
using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Battle;
using Models.References.Interact;
using Models.References.SecurityAlarm;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.LootNode;

[BinarySerializable]
public class LocationLootNodeDescription : MyEnumItem
{
	public int EntityId { get; }

	public Func<LootNodeDescription> LootNodeDescriptionFunc { get; }

	public LootNodeDescription LootNodeDescription => null;

	public Func<LootNodeLootDescription> LootNodeLootDescriptionFunc { get; }

	public LootNodeLootDescription LootNodeLootDescription => null;

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public Vector3 InteractPoint { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; }

	public InteractDescription InteractDescription { get; }

	public Func<LocationSecurityAlarmDescription> SecurityAlarmDescriptionFunc { get; }

	public LocationSecurityAlarmDescription SecurityAlarmDescription => null;

	public float SpawnProbability { get; }

	public bool IsSpawnGuaranteed { get; }

	public Lazy<HashSet<PlayerRoleDescription>> AvailableForUseRolesLazy { get; }

	public HashSet<PlayerRoleDescription> AvailableForUseRoles => null;

	public LocationLootNodeDescription(string id, int index, int entityId, Func<LootNodeDescription> lootNodeDescriptionFunc, Func<LootNodeLootDescription> lootNodeLootDescriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc, float spawnProbability)
		: base(null, 0)
	{
	}

	private LocationLootNodeDescription(string id, int index, int entityId, Func<LootNodeDescription> lootNodeDescriptionFunc, Func<LootNodeLootDescription> lootNodeLootDescriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc, float spawnProbability, Lazy<HashSet<PlayerRoleDescription>> availableForUseRolesLazy)
		: base(null, 0)
	{
	}

	public static LocationLootNodeDescription New(string id, int index, int entityId, LootNodeDescription lootNodeDescription, LootNodeLootDescription lootDescription, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, LocationSecurityAlarmDescription securityAlarmDescription, float spawnProbability, HashSet<PlayerRoleDescription> availableForUseRoles = null)
	{
		return null;
	}
}

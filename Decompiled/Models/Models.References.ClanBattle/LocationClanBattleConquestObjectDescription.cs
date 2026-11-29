using System;
using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.ClanBattle;

[BinarySerializable]
public class LocationClanBattleConquestObjectDescription
{
	public Vector3 Position { get; }

	public Func<ClanConquestObjectTypeDescription> ClanConquestObjectTypeFunc { get; }

	public ClanConquestObjectTypeDescription ClanConquestObjectType => null;

	public Vector3 FlagPosition { get; }

	public OBB FlagObb { get; }

	public LocationClanBattleTeamZoneDescription DefendTeamZone { get; }

	public LocationClanBattleTeamZoneDescription AttackTeamZone { get; }

	public AABB FlagAabb { get; }

	public int EntityId { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; }

	public LocationClanBattleConquestObjectDescription(Func<ClanConquestObjectTypeDescription> clanConquestObjectTypeFunc, Vector3 flagPosition, OBB flagObb, LocationClanBattleTeamZoneDescription defendTeamZone, LocationClanBattleTeamZoneDescription attackTeamZone, Vector3 position, int entityId, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
	{
	}

	public static LocationClanBattleConquestObjectDescription New(ClanConquestObjectTypeDescription clanConquestObjectType, Vector3 flagPosition, OBB flagObb, LocationClanBattleTeamZoneDescription defendTeamZone, LocationClanBattleTeamZoneDescription attackTeamZone, Vector3 position, int entityId, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
	{
		return null;
	}
}

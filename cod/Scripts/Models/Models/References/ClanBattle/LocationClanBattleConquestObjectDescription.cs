using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.MathUtils;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.ClanBattle
{
	[BinarySerializable]
	public class LocationClanBattleConquestObjectDescription
	{
		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<ClanConquestObjectTypeDescription> _003CClanConquestObjectTypeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CFlagPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OBB _003CFlagObb_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationClanBattleTeamZoneDescription _003CDefendTeamZone_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationClanBattleTeamZoneDescription _003CAttackTeamZone_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AABB _003CFlagAabb_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreStaticBodies_003Ek__BackingField;

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Func<ClanConquestObjectTypeDescription> ClanConquestObjectTypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CClanConquestObjectTypeFunc_003Ek__BackingField;
			}
		}

		public ClanConquestObjectTypeDescription ClanConquestObjectType
		{
			get
			{
				return null;
			}
		}

		public Vector3 FlagPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CFlagPosition_003Ek__BackingField;
			}
		}

		public OBB FlagObb
		{
			[CompilerGenerated]
			get
			{
				return _003CFlagObb_003Ek__BackingField;
			}
		}

		public LocationClanBattleTeamZoneDescription DefendTeamZone
		{
			[CompilerGenerated]
			get
			{
				return _003CDefendTeamZone_003Ek__BackingField;
			}
		}

		public LocationClanBattleTeamZoneDescription AttackTeamZone
		{
			[CompilerGenerated]
			get
			{
				return _003CAttackTeamZone_003Ek__BackingField;
			}
		}

		public AABB FlagAabb
		{
			[CompilerGenerated]
			get
			{
				return _003CFlagAabb_003Ek__BackingField;
			}
		}

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public Vector3 InteractPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractPoint_003Ek__BackingField;
			}
		}

		public InteractDescription InteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractDescription_003Ek__BackingField;
			}
		}

		public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractIgnoreStaticBodies_003Ek__BackingField;
			}
		}

		public LocationClanBattleConquestObjectDescription(Func<ClanConquestObjectTypeDescription> clanConquestObjectTypeFunc, Vector3 flagPosition, OBB flagObb, LocationClanBattleTeamZoneDescription defendTeamZone, LocationClanBattleTeamZoneDescription attackTeamZone, Vector3 position, int entityId, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
		{
		}

		public static LocationClanBattleConquestObjectDescription New(ClanConquestObjectTypeDescription clanConquestObjectType, Vector3 flagPosition, OBB flagObb, LocationClanBattleTeamZoneDescription defendTeamZone, LocationClanBattleTeamZoneDescription attackTeamZone, Vector3 position, int entityId, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
		{
			return null;
		}
	}
}

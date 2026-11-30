using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Physics.PhysicsBodies;
using Models.References.Battle;
using Models.References.Interact;
using Models.References.SecurityAlarm;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.LootNode
{
	[BinarySerializable]
	public class LocationLootNodeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<LootNodeDescription> _003CLootNodeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<LootNodeLootDescription> _003CLootNodeLootDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreStaticBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<LocationSecurityAlarmDescription> _003CSecurityAlarmDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSpawnProbability_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsSpawnGuaranteed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<HashSet<PlayerRoleDescription>> _003CAvailableForUseRolesLazy_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public Func<LootNodeDescription> LootNodeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CLootNodeDescriptionFunc_003Ek__BackingField;
			}
		}

		public LootNodeDescription LootNodeDescription
		{
			get
			{
				return null;
			}
		}

		public Func<LootNodeLootDescription> LootNodeLootDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CLootNodeLootDescriptionFunc_003Ek__BackingField;
			}
		}

		public LootNodeLootDescription LootNodeLootDescription
		{
			get
			{
				return null;
			}
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Quaternion Orientation
		{
			[CompilerGenerated]
			get
			{
				return _003COrientation_003Ek__BackingField;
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

		public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractIgnoreStaticBodies_003Ek__BackingField;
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

		public Func<LocationSecurityAlarmDescription> SecurityAlarmDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSecurityAlarmDescriptionFunc_003Ek__BackingField;
			}
		}

		public LocationSecurityAlarmDescription SecurityAlarmDescription
		{
			get
			{
				return null;
			}
		}

		public float SpawnProbability
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnProbability_003Ek__BackingField;
			}
		}

		public bool IsSpawnGuaranteed
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSpawnGuaranteed_003Ek__BackingField;
			}
		}

		public Lazy<HashSet<PlayerRoleDescription>> AvailableForUseRolesLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CAvailableForUseRolesLazy_003Ek__BackingField;
			}
		}

		public HashSet<PlayerRoleDescription> AvailableForUseRoles
		{
			get
			{
				return null;
			}
		}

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
}

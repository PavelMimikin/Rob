using Framework.Core.Collections;
using Models.Models.AccessEntity;
using Models.Models.LootObjectModel.Static;
using Models.Models.PhysicsBodies;
using Models.Models.ProlongedInteraction;
using Models.Physics.PhysicsBodies;
using Models.References.Battle;
using Models.References.Location;

namespace Models.Utils.Extensions
{
	public static class AccessEntityExtensions
	{
		public static bool TryGetLockingAccessEntity(this StaticLootObjectModel lootObjectModel, ComputedLocationDescription location, ReadOnly.Dictionary<int, AccessEntityModel> accessEntities, out AccessEntityModel accessEntityModel)
		{
			accessEntityModel = null;
			return false;
		}

		public static bool TryGetLockedLootObject(this AccessEntityModel accessEntityModel, ComputedLocationDescription location, ReadOnly.Dictionary<int, StaticLootObjectModel> staticLootObjects, out StaticLootObjectModel lootObjectModel)
		{
			lootObjectModel = null;
			return false;
		}

		public static bool IsLockedLootObjectTaken(this AccessEntityModel accessEntityModel, ComputedLocationDescription location, ReadOnly.Dictionary<int, StaticLootObjectModel> staticLootObjects)
		{
			return false;
		}

		public static bool HasAvailableActions(this AccessEntityModel accessEntityModel, PlayerRoleDescription role, ProlongedInteractionModel prolongedInteraction, ComputedLocationDescription location, ReadOnly.Dictionary<int, StaticLootObjectModel> staticLootObjects)
		{
			return false;
		}

		public static bool IsLockedLootObjectAvailable(this AccessEntityModel accessEntityModel, PlayerRoleDescription role)
		{
			return false;
		}

		public static bool IsColliderDisabledByAccessEntity(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId)
		{
			return false;
		}

		public static bool IsColliderDisabledByAccessEntity(PhysicsBodyId bodyId, AccessEntityModel accessEntityModel)
		{
			return false;
		}
	}
}

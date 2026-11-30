using System;
using System.Numerics;
using Models.Models.PhysicsBodies;
using Models.Physics.PhysicsBodies;
using Models.References.BreakableCollider;

namespace Models.Physics.Utils
{
	public static class RaycastUtils
	{
		public static void RemoveBrokenColliders(RaycastResult result, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public static void RemoveBreakableColliders(RaycastResult result, PhysicsBodiesModel physicsBodiesModel, Func<BreakableColliderDescription, bool> filter)
		{
		}

		public static void RemoveLootObjects(RaycastResult result, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public static void RemoveTakenLootObjects(RaycastResult result, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public static void RemoveVigilantNpcColliders(RaycastResult result, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public static void RemoveCameraColliders(RaycastResult result, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public static void RemoveAccessEntitiesDisabledColliders(RaycastResult result, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public static void RemoveTransparentViewColliders(RaycastResult result, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public static void RemoveCollidersWithHitBoxes(RaycastResult result, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public static void RemoveVulnerableEntitiesBetweenCharacterAndCamera(RaycastResult result, PhysicsBodiesModel physicsBodiesModel, float shotStartOffsetFromCamera)
		{
		}

		public static void RemoveCollidersWithHitBoxesAndWithoutHitBoxesAccess(RaycastResult result, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public static bool GetClosestContactFromResult(RaycastResult result, out Vector3 position, out Vector3 normal, out PhysicsBodyId bodyId, out float sqrDistance, out int hitType, out byte surfaceType)
		{
			position = default(Vector3);
			normal = default(Vector3);
			bodyId = default(PhysicsBodyId);
			sqrDistance = default(float);
			hitType = default(int);
			surfaceType = default(byte);
			return false;
		}

		public static void SortResultByDistance(RaycastResult result)
		{
		}
	}
}

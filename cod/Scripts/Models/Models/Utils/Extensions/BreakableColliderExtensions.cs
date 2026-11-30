using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.BreakableColliderSet;
using Models.Models.Door;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.ShotEvents;
using Models.Physics.PhysicsBodies;
using Models.References.BreakableCollider;

namespace Models.Utils.Extensions
{
	public static class BreakableColliderExtensions
	{
		public const float HighVelocityContactBottomLimit = 15f;

		public static bool IsBreakableCollider(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId)
		{
			return false;
		}

		public static bool IsBrokenCollider(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId)
		{
			return false;
		}

		public static bool IsNotBrokenBreakableCollider(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId)
		{
			return false;
		}

		public static bool TryGetBreakableColliderDescription(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId, out BreakableColliderDescription breakableCollider)
		{
			breakableCollider = null;
			return false;
		}

		public static bool TryGetSetBreakableColliderDescription(BreakableColliderSetModel breakableColliderSetModel, PhysicsBodyId bodyId, out BreakableColliderDescription breakableCollider)
		{
			breakableCollider = null;
			return false;
		}

		public static bool TryGetDoorBreakableColliderDescription(DoorModel doorModel, PhysicsBodyId bodyId, out BreakableColliderDescription breakableCollider)
		{
			breakableCollider = null;
			return false;
		}

		public static bool TryHitBreakableCollider(PhysicsSceneModel physicsSceneModel, BreakableColliderSetModel breakableColliderSetModel, int breakInitiatorEntityId, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 hitSourcePosition, [In][IsReadOnly] ref Vector3 hitPosition, BreakableColliderHitTypeDescription hitType)
		{
			return false;
		}

		public static bool TryHitDoorBreakableCollider(PhysicsSceneModel physicsSceneModel, DoorModel doorModel, int breakInitiatorEntityId, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 hitSourcePosition, [In][IsReadOnly] ref Vector3 hitPosition, BreakableColliderHitTypeDescription hitType)
		{
			return false;
		}

		private static void CalculateHitArgs(PhysicsSceneModel physicsSceneModel, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 hitSourcePosition, [In][IsReadOnly] ref Vector3 hitPosition, out Vector3 hitLocalPosition, out Vector3 hitLocalDirection)
		{
			hitLocalPosition = default(Vector3);
			hitLocalDirection = default(Vector3);
		}

		public static void RestoreAllBreakableCollidersInSet(BreakableColliderSetModel breakableColliderSetModel)
		{
		}

		public static void RestoreBreakableCollider(BreakableColliderSetModel breakableColliderSetModel, int breakableColliderIndex)
		{
		}

		public static void RestoreAllBreakableCollidersInDoor(DoorModel doorModel)
		{
		}

		public static void RestoreDoorBreakableCollider(DoorModel doorModel, int breakableColliderIndex)
		{
		}

		public static BreakableColliderHitTypeDescription GetHitTypeByShotEventType(ShotEventType shotEventType)
		{
			return null;
		}

		public static bool CanBreakByShotType(BreakableColliderDescription breakableColliderDescription, ShotEventType shotEventType)
		{
			return false;
		}
	}
}

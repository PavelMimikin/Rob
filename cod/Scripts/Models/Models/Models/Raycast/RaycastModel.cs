using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.HitBox.Data;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;
using Models.Physics.Scene;
using Models.Physics.Utils;

namespace Models.Models.Raycast
{
	public class RaycastModel
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly bool _hitBoxesEnabled;

		private readonly RaycastResult _physicsResult;

		private readonly RaycastResult _hitBoxResult;

		private readonly RaycastResult _innerResult;

		private static readonly HashSet<PhysicsBodyId> _innerIgnoreRigidBodies;

		public RaycastModel(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, bool hitBoxesEnabled)
		{
		}

		public bool TargetRaycast(PhysicsData physicsData, HitBoxesData hitBoxesData, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, float shotStartOffsetFromCamera, PhysicsBodyId ignoreBodyId, out Vector3 contactPosition, out float contactSqrDistance, out PhysicsBodyId contactBodyId)
		{
			contactPosition = default(Vector3);
			contactSqrDistance = default(float);
			contactBodyId = default(PhysicsBodyId);
			return false;
		}

		public bool BattleAssistanceRaycast(PhysicsData physicsData, HitBoxesData hitBoxesData, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength)
		{
			return false;
		}

		public void ShotDirectionRaycast(PhysicsData physicsData, HitBoxesData hitBoxesData, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, float shotStartOffsetFromCamera, PhysicsBodyId ignoreBodyId, RaycastResult result)
		{
		}

		public void ShotRaycast(PhysicsData physicsData, HitBoxesData hitBoxesData, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, float shotStartOffsetFromCamera, PhysicsBodyId ignoreBodyId, RaycastResult result)
		{
		}

		public void PredictShotRaycast(PhysicsData physicsData, HitBoxesData hitBoxesData, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, float shotStartOffsetFromCamera, PhysicsBodyId ignoreBodyId, RaycastResult result)
		{
		}

		public Vector3 SafeZoneWarpPositionRaycast(PhysicsData physicsData, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength)
		{
			return default(Vector3);
		}

		public bool SafeZoneWarpPositionOnObstacleRaycast(PhysicsData physicsData, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, HashSet<PhysicsBodyId> obstacleBodyIds, out Vector3 position)
		{
			position = default(Vector3);
			return false;
		}

		private bool InteractRaycast(PhysicsData physicsData, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, HashSet<PhysicsBodyId> ignoreBodies, RaycastResult result)
		{
			return false;
		}

		public bool InteractRaycast(PhysicsData physicsData, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, HashSet<PhysicsBodyId> ignoreBodies)
		{
			return false;
		}

		public bool InteractRaycast(PhysicsData physicsData, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, HashSet<PhysicsBodyId> ignoreBodies, out Vector3 contactPosition, out PhysicsBodyId contactBodyId)
		{
			contactPosition = default(Vector3);
			contactBodyId = default(PhysicsBodyId);
			return false;
		}

		public bool GrenadeHitTargetRaycast(PhysicsData physicsData, HitBoxesData hitBoxesData, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, HashSet<PhysicsBodyId> ignoreBodies)
		{
			return false;
		}

		public bool GrenadeThroughTransparentViewCollidersRaycast(PhysicsData physicsData, HitBoxesData hitBoxesData, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, HashSet<PhysicsBodyId> ignoreBodies)
		{
			return false;
		}

		public bool HelicopterVfxRaycast(PhysicsData physicsData, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, PhysicsBodyId ignoreBodyId, out Vector3 position, out byte surfaceType)
		{
			position = default(Vector3);
			surfaceType = default(byte);
			return false;
		}

		public void SimpleDotPhysicsRaycast(PhysicsData physicsData, HitBoxesData hitBoxesData, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, PhysicsBodyId ignoreBodyId, bool calculateSurfaceType, Func<int, bool> bodyTypeFilter, RaycastResult result)
		{
		}

		private void RaycastQuery(PhysicsData physicsData, HitBoxesData hitBoxesData, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, HashSet<PhysicsBodyId> ignoreBodies, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, bool calculateSurfaceType, RaycastResult result)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static HashSet<PhysicsBodyId> GetIgnoreBodiesSet(PhysicsBodyId ignoreBodyId)
		{
			return null;
		}
	}
}

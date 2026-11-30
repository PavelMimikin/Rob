using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.HitBox.Data;
using Models.HitBox.SphereCast.Data;
using Models.MathUtils;
using Models.Models.PhysicsBodies;
using Models.Physics.BroadPhase.BroadPhaseCallbacks;
using Models.Physics.PhysicsBodies;
using Models.Physics.Scene;
using Models.Physics.SphereCast.Data;

namespace Models.Models.SphereCast
{
	public class SphereCastModel
	{
		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly IBroadPhaseCallback _broadPhaseCallback;

		private readonly SphereCastBroadPhaseResult _broadPhaseResult;

		private readonly SphereCastResult _narrowPhaseResult;

		private readonly HitBoxSphereCastBroadPhaseResult _hitBoxBroadPhaseResult;

		private static readonly HashSet<PhysicsBodyId> _innerIgnoreBodies;

		private const int _battleCharacterGroundExcludeTypeFilter = 2304;

		private const int _battleCharacterGroundWithOnlyStaticIncludeTypeFilter = 2;

		private const int _freeSpaceForJumpExcludeTypeFilter = 2304;

		private const int _freeSpaceForCrouchExcludeTypeFilter = 2304;

		private const int _safeZoneWarpPointExcludeTypeFilter = 2304;

		public SphereCastModel(PhysicsBodiesModel physicsBodiesModel, IBroadPhaseCallback broadPhaseCallback)
		{
		}

		public void BattleCharacterGroundSphereCast(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLengthDefault, float castRadiusDefault, float castLengthVsCharacter, float castRadiusVsCharacter, PhysicsBodyId characterBodyId, float groundSurfaceMinCos, bool onlyStaticCanBeGround, SphereCastResult result)
		{
		}

		public bool CheckFreeSpaceForJump(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float staticCastLength, float dynamicCastLengthDefault, float castRadiusDefault, float dynamicCastLengthVsCharacter, float castRadiusVsCharacter, PhysicsBodyId characterBodyId)
		{
			return false;
		}

		public bool CheckFreeSpaceForCrouch(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLengthDefault, float castRadiusDefault, float castLengthVsCharacter, float castRadiusVsCharacter, PhysicsBodyId characterBodyId)
		{
			return false;
		}

		public Vector3 LeanCameraToObstacle(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castTo, float castRadius, PhysicsBodyId ignoreBodyId)
		{
			return default(Vector3);
		}

		public bool IsHitRuntimeBody(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId)
		{
			return false;
		}

		public bool IsHitRuntimeBody(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castTo, float castRadius, PhysicsBodyId bodyId)
		{
			return false;
		}

		public bool IsHitBakedBody(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId)
		{
			return false;
		}

		public bool IsHitBakedBody(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castTo, float castRadius, PhysicsBodyId bodyId)
		{
			return false;
		}

		public bool CheckFreeSpaceForSafeZoneWarpPoint(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castTo, float castRadius, HashSet<PhysicsBodyId> ignoreBodyIds)
		{
			return false;
		}

		public void MeleeAttackTargetSphereCast(PhysicsData data, HitBoxesData hitBoxesData, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId ignoreBodyId, HitBoxSphereCastResult hitBoxResult, SphereCastResult result)
		{
		}

		public bool PhysicsDebugSphereCast(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, out Vector3 contactPosition, out Vector3 contactNormal, out byte contactSurfaceType)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			contactSurfaceType = default(byte);
			return false;
		}

		private static void SphereCastNarrowPhaseDefault(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref AABB bounds, bool calculateSurfaceType, SphereCastBroadPhaseResult broadPhaseResult, SphereCastResult result)
		{
		}

		private static void SphereCastWithOverlapNarrowPhaseDefault(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref AABB bounds, bool calculateSurfaceType, SphereCastBroadPhaseResult broadPhaseResult, SphereCastResult result)
		{
		}

		private static void HitBoxSphereCastNarrowPhaseDefault(HitBoxesData hitBoxesData, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, Func<int, bool> hitTypeFilter, HitBoxSphereCastBroadPhaseResult broadPhaseResult, HitBoxSphereCastResult result)
		{
		}

		private static void HitBoxSphereCastWithOverlapNarrowPhaseDefault(HitBoxesData hitBoxesData, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, Func<int, bool> hitTypeFilter, HitBoxSphereCastBroadPhaseResult broadPhaseResult, HitBoxSphereCastResult result)
		{
		}

		private static bool IsHitNarrowPhaseDefault(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref AABB bounds, SphereCastBroadPhaseResult broadPhaseResult)
		{
			return false;
		}

		private static void SphereCastNarrowPhaseCharacterPhysics(PhysicsData data, PhysicsBodiesModel physicsBodiesModel, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLengthDefault, float castRadiusDefault, float castLengthVsCharacter, float castRadiusVsCharacter, [In][IsReadOnly] ref AABB bounds, bool calculateSurfaceType, SphereCastBroadPhaseResult broadPhaseResult, SphereCastResult result)
		{
		}

		private static bool IsHitNarrowPhaseCharacterPhysics(PhysicsData data, PhysicsBodiesModel physicsBodiesModel, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLengthDefault, float castRadiusDefault, float castLengthVsCharacter, float castRadiusVsCharacter, [In][IsReadOnly] ref AABB bounds, SphereCastBroadPhaseResult broadPhaseResult)
		{
			return false;
		}

		private static AABB CalculateBoundsForCharacterPhysics([In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLengthDefault, float castRadiusDefault, float castLengthVsCharacter, float castRadiusVsCharacter)
		{
			return default(AABB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static HashSet<PhysicsBodyId> GetIgnoreBodiesSet(PhysicsBodyId ignoreBodyId)
		{
			return null;
		}
	}
}

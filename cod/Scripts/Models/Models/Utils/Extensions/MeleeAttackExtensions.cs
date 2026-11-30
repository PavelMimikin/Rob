using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.HitBox.Data;
using Models.HitBox.SphereCast.Data;
using Models.Models.PhysicsBodies;
using Models.Models.SphereCast;
using Models.Physics.PhysicsBodies;
using Models.Physics.Scene;
using Models.Physics.SphereCast.Data;

namespace Models.Utils.Extensions
{
	public static class MeleeAttackExtensions
	{
		private struct MeleeAttackHit
		{
			public PhysicsBodyId ContactBodyId;

			public int ContactHitBoxId;

			public bool ContactOverlap;

			public Vector3 ContactPosition;

			public Vector3 ContactNormal;

			public float ContactDistance;

			public override string ToString()
			{
				return null;
			}
		}

		private static readonly HitBoxSphereCastResult _hitBoxSphereCastResult;

		private static readonly SphereCastResult _sphereCastResult;

		private static MeleeAttackHit[] _meleeAttackHits;

		public static bool IsMeleeTarget(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId)
		{
			return false;
		}

		public static Vector3 CalculateTarget(SphereCastModel sphereCastModel, PhysicsData data, HitBoxesData hitBoxesData, [In][IsReadOnly] ref Vector3 sourceBodyPosition, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, float minTargetYawCos, PhysicsBodyId ignoreBodyId)
		{
			return default(Vector3);
		}

		private static Span<MeleeAttackHit> CollectMeleeHits(HitBoxSphereCastResult hitBoxSphereCastResult, SphereCastResult sphereCastResult)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<MeleeAttackHit>);
		}

		private static bool TryGetTargetHit(PhysicsData data, [In][IsReadOnly] ref Vector3 sourceBodyPosition, [In][IsReadOnly] ref Vector3 sourceCastDirection, float minTargetYawCos, Span<MeleeAttackHit> hits, out MeleeAttackHit targetHit)
		{
			targetHit = default(MeleeAttackHit);
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static float CalculateTargetYawCos(PhysicsData data, [In][IsReadOnly] ref Vector3 sourcePosition, [In][IsReadOnly] ref Vector3 sourceDirection, PhysicsBodyId targetBodyId)
		{
			return 0f;
		}

		private static Vector3 CalculateTargetPosition(PhysicsData data, HitBoxesData hitBoxesData, [In][IsReadOnly] ref MeleeAttackHit targetHit, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength)
		{
			return default(Vector3);
		}
	}
}

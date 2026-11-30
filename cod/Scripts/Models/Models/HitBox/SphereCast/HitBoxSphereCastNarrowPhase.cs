using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.HitBox.Data;
using Models.HitBox.Data.Shapes;
using Models.HitBox.SphereCast.Data;
using Models.Physics.Collections.Data;
using Models.Physics.PhysicsBodies;
using Models.Physics.Shapes.Data.Hull;

namespace Models.HitBox.SphereCast
{
	public static class HitBoxSphereCastNarrowPhase
	{
		public static void ClearResult(HitBoxSphereCastResult result)
		{
		}

		public static bool SphereOverlapHitBox(HitBoxesData data, int hitBoxId, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, Func<int, bool> hitTypeFilter, HitBoxSphereCastResult result)
		{
			return false;
		}

		public static void SphereCastHitBox(HitBoxesData data, int hitBoxId, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, Func<int, bool> hitTypeFilter, HitBoxSphereCastResult result)
		{
		}

		private static bool SphereCastHitBoxPart(HitBoxShapesData shapes, HitBoxShapeType shapeType, int shapeId, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			contactDistance = default(float);
			return false;
		}

		private static bool SphereCastSpherePart(HitBoxSphereShape[] shapes, int shapeId, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			contactDistance = default(float);
			return false;
		}

		private static bool SphereCastCapsulePart(HitBoxCapsuleShape[] shapes, int shapeId, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			contactDistance = default(float);
			return false;
		}

		private static bool SphereCastBoxPart(HitBoxBoxShape[] shapes, int shapeId, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			contactDistance = default(float);
			return false;
		}

		private static bool SphereCastHullPart(HitBoxHullShape[] shapes, PhysicsLinkedListData<HullShapeData> hullData, int shapeId, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			contactDistance = default(float);
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool AABBSphereCastTest([In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, float minX, float minY, float minZ, float maxX, float maxY, float maxZ)
		{
			return false;
		}

		private static void SphereCastAddContactToResult(PhysicsBodyId bodyId, int hitBoxId, [In][IsReadOnly] ref Vector3 contactPosition, [In][IsReadOnly] ref Vector3 contactNormal, float contactDistance, byte contactSurfaceType, HitBoxSphereCastResult result)
		{
		}

		private static void SphereCastAddOverlapContactToResult(PhysicsBodyId bodyId, int hitBoxId, byte contactSurfaceType, HitBoxSphereCastResult result)
		{
		}
	}
}

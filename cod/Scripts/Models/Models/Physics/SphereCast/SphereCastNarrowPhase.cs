using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils;
using Models.Physics.PhysicsBodies;
using Models.Physics.Scene;
using Models.Physics.SphereCast.Data;
using Models.Physics.SphereCastTests.Data;
using Models.Physics.Types;

namespace Models.Physics.SphereCast
{
	public static class SphereCastNarrowPhase
	{
		private static readonly TerrainSphereCastTestResult _terrainSphereCastTestResult;

		public static void ClearResult(SphereCastResult result)
		{
		}

		public static bool SphereOverlapBody(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, SphereCastResult result)
		{
			return false;
		}

		public static void SphereCastBody(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref AABB bounds, bool calculateSurfaceType, SphereCastResult result)
		{
		}

		public static void SphereCastRuntimeBodyAsPlayer(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, float playerLength, float playerRadius, byte playerSurfaceType, SphereCastResult result)
		{
		}

		public static bool IsHitBody(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref AABB bounds)
		{
			return false;
		}

		public static bool IsHitRuntimeBody(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref AABB bounds, PhysicsBodyId bodyId)
		{
			return false;
		}

		public static bool IsHitBakedBody(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId)
		{
			return false;
		}

		public static bool IsHitRuntimeBodyAsPlayer(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, float playerLength, float playerRadius)
		{
			return false;
		}

		private static void SphereCastSingleShapeRuntimeBody(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId, bool calculateSurfaceType, SphereCastResult result)
		{
		}

		private static void SphereCastCompoundShapeRuntimeBody(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref AABB bounds, PhysicsBodyId bodyId, bool calculateSurfaceType, SphereCastResult result)
		{
		}

		private static void SphereCastBakedBody(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId, bool calculateSurfaceType, SphereCastResult result)
		{
		}

		private static bool IsHitSingleShapeRuntimeBody(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId)
		{
			return false;
		}

		private static bool IsHitCompoundShapeRuntimeBody(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref AABB bounds, PhysicsBodyId bodyId)
		{
			return false;
		}

		private static void SphereCastRuntimeBodyShape(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 shapePosition, [In][IsReadOnly] ref Quaternion shapeOrientation, ShapeType shapeType, int shapeId, bool calculateSurfaceType, SphereCastResult result)
		{
		}

		private static void SphereCastBakedBodyShape(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId, bool calculateSurfaceType, SphereCastResult result)
		{
		}

		private static bool IsHitRuntimeBodyShape(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 shapePosition, [In][IsReadOnly] ref Quaternion shapeOrientation, ShapeType shapeType, int shapeId)
		{
			return false;
		}

		private static bool IsHitBakedBodyShape(PhysicsData data, [In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId)
		{
			return false;
		}

		private static void SphereCastAddContactToResult(PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 contactPosition, [In][IsReadOnly] ref Vector3 contactNormal, float contactDistance, byte contactSurfaceType, SphereCastResult result)
		{
		}

		private static void SphereCastAddOverlapContactToResult(PhysicsBodyId bodyId, SphereCastResult result)
		{
		}
	}
}

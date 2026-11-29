using System.Numerics;
using Models.MathUtils;
using Models.Physics.PhysicsBodies;
using Models.Physics.Scene;
using Models.Physics.SphereCast.Data;
using Models.Physics.SphereCastTests.Data;
using Models.Physics.Types;

namespace Models.Physics.SphereCast;

public static class SphereCastNarrowPhase
{
	private static readonly TerrainSphereCastTestResult _terrainSphereCastTestResult;

	public static void ClearResult(SphereCastResult result)
	{
	}

	public static bool SphereOverlapBody(PhysicsData data, PhysicsBodyId bodyId, in Vector3 sphereCenter, float sphereRadius, SphereCastResult result)
	{
		return false;
	}

	public static void SphereCastBody(PhysicsData data, PhysicsBodyId bodyId, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in AABB bounds, bool calculateSurfaceType, SphereCastResult result)
	{
	}

	public static void SphereCastRuntimeBodyAsPlayer(PhysicsData data, PhysicsBodyId bodyId, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, float playerLength, float playerRadius, byte playerSurfaceType, SphereCastResult result)
	{
	}

	public static bool IsHitBody(PhysicsData data, PhysicsBodyId bodyId, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in AABB bounds)
	{
		return false;
	}

	public static bool IsHitRuntimeBody(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in AABB bounds, PhysicsBodyId bodyId)
	{
		return false;
	}

	public static bool IsHitBakedBody(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId)
	{
		return false;
	}

	public static bool IsHitRuntimeBodyAsPlayer(PhysicsData data, PhysicsBodyId bodyId, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, float playerLength, float playerRadius)
	{
		return false;
	}

	private static void SphereCastSingleShapeRuntimeBody(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId, bool calculateSurfaceType, SphereCastResult result)
	{
	}

	private static void SphereCastCompoundShapeRuntimeBody(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in AABB bounds, PhysicsBodyId bodyId, bool calculateSurfaceType, SphereCastResult result)
	{
	}

	private static void SphereCastBakedBody(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId, bool calculateSurfaceType, SphereCastResult result)
	{
	}

	private static bool IsHitSingleShapeRuntimeBody(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId)
	{
		return false;
	}

	private static bool IsHitCompoundShapeRuntimeBody(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in AABB bounds, PhysicsBodyId bodyId)
	{
		return false;
	}

	private static void SphereCastRuntimeBodyShape(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId, in Vector3 shapePosition, in Quaternion shapeOrientation, ShapeType shapeType, int shapeId, bool calculateSurfaceType, SphereCastResult result)
	{
	}

	private static void SphereCastBakedBodyShape(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId, bool calculateSurfaceType, SphereCastResult result)
	{
	}

	private static bool IsHitRuntimeBodyShape(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId, in Vector3 shapePosition, in Quaternion shapeOrientation, ShapeType shapeType, int shapeId)
	{
		return false;
	}

	private static bool IsHitBakedBodyShape(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId)
	{
		return false;
	}

	private static void SphereCastAddContactToResult(PhysicsBodyId bodyId, in Vector3 contactPosition, in Vector3 contactNormal, float contactDistance, byte contactSurfaceType, SphereCastResult result)
	{
	}

	private static void SphereCastAddOverlapContactToResult(PhysicsBodyId bodyId, SphereCastResult result)
	{
	}
}

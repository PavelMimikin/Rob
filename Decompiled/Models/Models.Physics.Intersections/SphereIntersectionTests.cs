using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.Physics.RigidBodies.Data;
using Models.Physics.Scene;
using Models.Physics.Shapes.Data;
using Models.Physics.StaticShapes.Data;
using Models.Physics.Types;

namespace Models.Physics.Intersections;

public static class SphereIntersectionTests
{
	public static bool TestBody(PhysicsData data, in Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId)
	{
		return false;
	}

	public static bool TestRuntimeBody(PhysicsData data, in Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId)
	{
		return false;
	}

	public static bool TestBakedBody(PhysicsData data, in Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId)
	{
		return false;
	}

	private static bool TestCompoundRuntimeBody(PhysicsShapesData shapesData, in Vector3 sphereCenter, float sphereRadius, ref RigidBodyData body)
	{
		return false;
	}

	private static bool TestRuntimeShape(PhysicsShapesData shapesData, in Vector3 sphereCenter, float sphereRadius, in Vector3 shapePosition, in Quaternion shapeOrientation, ShapeType shapeType, int shapeId)
	{
		return false;
	}

	private static bool TestBakedShape(PhysicsStaticShapesData shapesData, in Vector3 sphereCenter, float sphereRadius, StaticShapeType shapeType, int shapeId)
	{
		return false;
	}
}

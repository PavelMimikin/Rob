using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.PhysicsBodies;
using Models.Physics.RigidBodies.Data;
using Models.Physics.Scene;
using Models.Physics.Shapes.Data;
using Models.Physics.StaticShapes.Data;
using Models.Physics.Types;

namespace Models.Physics.Intersections
{
	public static class SphereIntersectionTests
	{
		public static bool TestBody(PhysicsData data, [In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId)
		{
			return false;
		}

		public static bool TestRuntimeBody(PhysicsData data, [In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId)
		{
			return false;
		}

		public static bool TestBakedBody(PhysicsData data, [In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId)
		{
			return false;
		}

		private static bool TestCompoundRuntimeBody(PhysicsShapesData shapesData, [In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, ref RigidBodyData body)
		{
			return false;
		}

		private static bool TestRuntimeShape(PhysicsShapesData shapesData, [In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, [In][IsReadOnly] ref Vector3 shapePosition, [In][IsReadOnly] ref Quaternion shapeOrientation, ShapeType shapeType, int shapeId)
		{
			return false;
		}

		private static bool TestBakedShape(PhysicsStaticShapesData shapesData, [In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, StaticShapeType shapeType, int shapeId)
		{
			return false;
		}
	}
}

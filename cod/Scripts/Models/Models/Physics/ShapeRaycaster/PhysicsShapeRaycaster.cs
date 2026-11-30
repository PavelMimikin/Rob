using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Shapes.Data;
using Models.Physics.StaticShapes.Data;
using Models.Physics.Types;

namespace Models.Physics.ShapeRaycaster
{
	public static class PhysicsShapeRaycaster
	{
		public static bool RaycastStaticShape(PhysicsStaticShapesData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, StaticShapeType shapeType, int shapeId, Func<int, bool> hitTypeFilter, bool calculateSurfaceType, out Vector3 contactPosition, out Vector3 contactNormal, out byte surfaceType, out int hitType)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			surfaceType = default(byte);
			hitType = default(int);
			return false;
		}

		public static bool RaycastShape(PhysicsShapesData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, ShapeType shapeType, int shapeId, Func<int, bool> hitTypeFilter, bool calculateSurfaceType, out Vector3 contactPosition, out Vector3 contactNormal, out byte surfaceType, out int hitType)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			surfaceType = default(byte);
			hitType = default(int);
			return false;
		}
	}
}

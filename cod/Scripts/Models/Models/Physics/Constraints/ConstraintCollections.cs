using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.PhysicsBodies;
using Models.Physics.Scene;

namespace Models.Physics.Constraints
{
	public static class ConstraintCollections
	{
		public static int AddDistanceNormalConstraint(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 positionOffset, [In][IsReadOnly] ref Vector3 planePoint, [In][IsReadOnly] ref Vector3 planeNormal, float distance, float errorCorrection)
		{
			return 0;
		}

		public static void RemoveDistanceNormalConstraint(PhysicsData data, int id)
		{
		}

		public static int AddLinearVelocityLimitationConstraint(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 normal)
		{
			return 0;
		}

		public static void RemoveLinearVelocityLimitationConstraint(PhysicsData data, int id)
		{
		}

		public static int AddStaticContactConstraint(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 worldOffsetA, [In][IsReadOnly] ref Vector3 worldNormalOnB, float error, float errorCorrection, float restitution)
		{
			return 0;
		}

		public static void RemoveStaticContactConstraint(PhysicsData data, int id)
		{
		}

		public static void RemoveAllConstraintsForBody(PhysicsData data, PhysicsBodyId bodyId)
		{
		}
	}
}

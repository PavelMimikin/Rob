using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.Physics.Scene;

namespace Models.Physics.Constraints;

public static class ConstraintCollections
{
	public static int AddDistanceNormalConstraint(PhysicsData data, PhysicsBodyId bodyId, in Vector3 positionOffset, in Vector3 planePoint, in Vector3 planeNormal, float distance, float errorCorrection)
	{
		return 0;
	}

	public static void RemoveDistanceNormalConstraint(PhysicsData data, int id)
	{
	}

	public static int AddLinearVelocityLimitationConstraint(PhysicsData data, PhysicsBodyId bodyId, in Vector3 normal)
	{
		return 0;
	}

	public static void RemoveLinearVelocityLimitationConstraint(PhysicsData data, int id)
	{
	}

	public static int AddStaticContactConstraint(PhysicsData data, PhysicsBodyId bodyId, in Vector3 worldOffsetA, in Vector3 worldNormalOnB, float error, float errorCorrection, float restitution)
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

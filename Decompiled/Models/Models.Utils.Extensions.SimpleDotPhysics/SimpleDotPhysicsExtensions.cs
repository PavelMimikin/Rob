using System;
using System.Numerics;
using Models.HitBox.Data;
using Models.Models.Raycast;
using Models.Physics.PhysicsBodies;
using Models.Physics.Scene;
using Models.Physics.Utils;
using Models.Utils.Extensions.SimpleDotPhysics.Types;

namespace Models.Utils.Extensions.SimpleDotPhysics;

public static class SimpleDotPhysicsExtensions
{
	private const float _rayLengthEps = 0.0001f;

	private const float _rayLengthSqrEps = 9.999999E-09f;

	public static Vector3 CalculatePositionForTs(long ts, in Vector3 sourcePosition, in Vector3 sourceVelocity, long sourceTs, float airResistanceAcceleration, float gravityAcceleration)
	{
		return default;
	}

	public static Vector3 CalculateVelocityForTs(long ts, in Vector3 sourceVelocity, long sourceTs, float airResistanceAcceleration, float gravityAcceleration)
	{
		return default;
	}

	public static void CalculatePathData(PhysicsData physicsData, HitBoxesData hitBoxesData, RaycastModel raycastModel, in Vector3 prevPosition, in Vector3 nextPosition, SimpleDotPhysicsState state, int collisionsCount, PhysicsBodyId ownerBodyId, Func<int, bool> bodyTypeFilter, RaycastResult raycastResult, out float invPathLength)
	{
		invPathLength = default;
	}
}

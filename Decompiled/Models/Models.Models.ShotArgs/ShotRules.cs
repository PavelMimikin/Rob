using System.Numerics;
using Models.HitBox.Data;
using Models.Models.Raycast;
using Models.Physics.PhysicsBodies;
using Models.Physics.Scene;
using Models.Physics.Utils;

namespace Models.Models.ShotArgs;

public static class ShotRules
{
	private const float _raycastEps = 0.01f;

	public static Vector3 CalculateCameraHitPosition(RaycastModel raycastModel, RaycastResult raycastResult, PhysicsData physicsData, HitBoxesData hitBoxesData, in Vector3 lookDirection, in Vector3 cameraOrigin, PhysicsBodyId ignoreBodyId, float range, float shotStartOffsetFromCamera)
	{
		return default;
	}

	public static bool TryCalculateShotHitPosition(RaycastModel raycastModel, RaycastResult raycastResult, PhysicsData physicsData, HitBoxesData hitBoxesData, in Vector3 lookDirection, in Vector3 shotOrigin, in Vector3 cameraHitPosition, float shotStartOffsetFromCamera, PhysicsBodyId ignoreBodyId, out Vector3 hitPosition, out PhysicsBodyId hitBodyId, out float sqrDistance)
	{
		hitPosition = default;
		hitBodyId = default;
		sqrDistance = default;
		return false;
	}

	public static float CalculateShotStartOffsetFromCamera(Vector3 cameraPosition, Vector3 shotPosition, Vector3 shotDirection)
	{
		return 0f;
	}
}

using UnityEngine;

namespace CinemachineTPSO;

internal static class CameraCollisionsExtension
{
	private static readonly SphereCastCameraExtension.SphereCastResult _sphereCastResult;

	public static Vector3 CalculateCameraShoulder(in Vector3 from, in Vector3 to, float cameraRadius, LayerMask layerMask, in string ignoreTag, float collisionCorrectionEps, ref float collisionCorrection)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static Vector3 ResolveCollisionsOnCameraLine(in Vector3 shoulderPosition, in Vector3 expectedCameraPosition, float deltaTime, float cameraRadius, LayerMask layerMask, in string ignoreTag, float dampingIntoCollision, float dampingFromCollision, float collisionCorrectionEps, ref float collisionCorrection)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}
}

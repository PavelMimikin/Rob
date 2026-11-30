using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace CinemachineTPSO
{
	internal static class CameraCollisionsExtension
	{
		private static readonly SphereCastCameraExtension.SphereCastResult _sphereCastResult;

		public static Vector3 CalculateCameraShoulder([In][IsReadOnly] ref Vector3 from, [In][IsReadOnly] ref Vector3 to, float cameraRadius, LayerMask layerMask, [In][IsReadOnly] ref string ignoreTag, float collisionCorrectionEps, ref float collisionCorrection)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static Vector3 ResolveCollisionsOnCameraLine([In][IsReadOnly] ref Vector3 shoulderPosition, [In][IsReadOnly] ref Vector3 expectedCameraPosition, float deltaTime, float cameraRadius, LayerMask layerMask, [In][IsReadOnly] ref string ignoreTag, float dampingIntoCollision, float dampingFromCollision, float collisionCorrectionEps, ref float collisionCorrection)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}
	}
}

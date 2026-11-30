using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.HitBox.Data;
using Models.Models.Raycast;
using Models.Physics.PhysicsBodies;
using Models.Physics.Scene;
using Models.Physics.Utils;

namespace Models.Models.ShotArgs
{
	public static class ShotRules
	{
		private const float _raycastEps = 0.01f;

		public static Vector3 CalculateCameraHitPosition(RaycastModel raycastModel, RaycastResult raycastResult, PhysicsData physicsData, HitBoxesData hitBoxesData, [In][IsReadOnly] ref Vector3 lookDirection, [In][IsReadOnly] ref Vector3 cameraOrigin, PhysicsBodyId ignoreBodyId, float range, float shotStartOffsetFromCamera)
		{
			return default(Vector3);
		}

		public static bool TryCalculateShotHitPosition(RaycastModel raycastModel, RaycastResult raycastResult, PhysicsData physicsData, HitBoxesData hitBoxesData, [In][IsReadOnly] ref Vector3 lookDirection, [In][IsReadOnly] ref Vector3 shotOrigin, [In][IsReadOnly] ref Vector3 cameraHitPosition, float shotStartOffsetFromCamera, PhysicsBodyId ignoreBodyId, out Vector3 hitPosition, out PhysicsBodyId hitBodyId, out float sqrDistance)
		{
			hitPosition = default(Vector3);
			hitBodyId = default(PhysicsBodyId);
			sqrDistance = default(float);
			return false;
		}

		public static float CalculateShotStartOffsetFromCamera(Vector3 cameraPosition, Vector3 shotPosition, Vector3 shotDirection)
		{
			return 0f;
		}
	}
}

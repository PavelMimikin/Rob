using System.Diagnostics;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.Physics.Utils;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class ShotBlockedDebugModel
	{
		public bool IsCalculated { get; private set; }

		public Vector3 ShotPosition { get; private set; }

		public Vector3 CameraHitPosition { get; private set; }

		public bool HasCameraHit { get; private set; }

		public PhysicsBodyId CameraHitBodyId { get; private set; }

		public bool HasShotHit { get; private set; }

		public Vector3 ShotHitPosition { get; private set; }

		public PhysicsBodyId ShotHitBodyId { get; private set; }

		[Conditional("DEVELOP")]
		public void Reset()
		{
		}

		[Conditional("DEVELOP")]
		public void SetAim(Vector3 shotPosition, Vector3 cameraHitPosition, RaycastResult cameraRaycastResult)
		{
		}

		[Conditional("DEVELOP")]
		public void SetShotHit(Vector3 shotHitPosition, PhysicsBodyId shotHitBodyId)
		{
		}
	}
}

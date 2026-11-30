using Content.Disposable;
using Game.Battle.Entities.Car;
using Game.Battle.PhysicsDebug.Utils.ManifoldPoints.Data;
using Game.Battle.PhysicsDebug.Utils.ManifoldPoints.Model;
using Game.Battle.PhysicsDebug.Utils.Raycasts.Model;
using Game.Battle.PhysicsDebug.View.Common;
using UnityEngine;

namespace Game.Battle.PhysicsDebug.View.Car
{
	public class PhysicsDebugCarView : MonoBehaviour
	{
		public Vector3 LinearVelocity;

		public float LinearVelocityMagnitude;

		[Space]
		public Vector3 AngularVelocity;

		public Vector3 AngularVelocityAxis;

		public float AngularVelocityMagnitude;

		[Space]
		public IDisposableContent<CarEntityView> CarEntityView;

		[Space]
		public PhysicsDebugTimeOffsetView TimeOffset;

		public PhysicsDebugDeadReckoningView DeadReckoning;

		[Space]
		public readonly PhysicsDebugCarWheelView[] Wheels;

		[Space]
		public PhysicsDebugManifoldData ManifoldsData;

		public readonly PhysicsDebugRaycastsModel WheelsRaycasts;

		public readonly PhysicsDebugManifoldPointsModel Manifolds;

		private void OnDrawGizmos()
		{
		}
	}
}

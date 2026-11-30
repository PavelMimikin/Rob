using Content.Disposable;
using Game.Battle.EntityModel.Helicopter.Views;
using Game.Battle.PhysicsDebug.Utils.Raycasts.Model;
using Game.Battle.PhysicsDebug.View.Common;
using UnityEngine;

namespace Game.Battle.PhysicsDebug.View.Helicopter
{
	public class PhysicsDebugHelicopterView : MonoBehaviour
	{
		public Vector3 LinearVelocity;

		public float LinearVelocityMagnitude;

		[Space]
		public Vector3 AngularVelocity;

		public Vector3 AngularVelocityAxis;

		public float AngularVelocityMagnitude;

		[Space]
		public IDisposableContent<HelicopterEntityView> HelicopterEntityView;

		[Space]
		public PhysicsDebugTimeOffsetView TimeOffset;

		public PhysicsDebugDeadReckoningView DeadReckoning;

		[Space]
		public readonly PhysicsDebugHelicopterWheelView[] Wheels;

		public readonly PhysicsDebugRaycastsModel WheelsRaycasts;

		private void OnDrawGizmos()
		{
		}
	}
}

using System.Numerics;

namespace Models.Timeline.Data.Internal
{
	public struct PhysicsBodyTimelineData
	{
		public bool BodyTouchAnyBeforeSubTick;

		public Vector3 CenterOfMassPosition;

		public Quaternion CenterOfMassOrientation;

		public Vector3 LinearVelocity;

		public Vector3 AngularVelocity;
	}
}

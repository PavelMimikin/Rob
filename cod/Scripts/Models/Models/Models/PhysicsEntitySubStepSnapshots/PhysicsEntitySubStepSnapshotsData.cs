using System.Numerics;

namespace Models.Models.PhysicsEntitySubStepSnapshots
{
	public struct PhysicsEntitySubStepSnapshotsData
	{
		public bool BodyTouchAnyBeforeSubTick;

		public Vector3 BodyPositionAfterSubTick;

		public Quaternion BodyOrientationAfterSubTick;

		public Vector3 BodyLinearVelocityAfterSubTick;

		public Vector3 BodyAngularVelocityAfterSubTick;
	}
}

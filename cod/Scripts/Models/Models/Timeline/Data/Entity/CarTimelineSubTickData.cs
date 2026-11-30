using System.Numerics;

namespace Models.Timeline.Data.Entity
{
	public struct CarTimelineSubTickData
	{
		public bool BodyTouchAnyBeforeSubTick;

		public Vector3 CenterOfMassPosition;

		public Quaternion CenterOfMassOrientation;

		public Vector3 LinearVelocity;

		public Vector3 AngularVelocity;
	}
}

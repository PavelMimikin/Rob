using System.Numerics;

namespace Models.Timeline.Data.Entity
{
	public struct GrenadeTimelineData
	{
		public Vector3 SourcePosition;

		public Vector3 SourceVelocity;

		public long SourceTs;

		public bool IsSleeping;
	}
}

using System.Numerics;
using Game.Battle.Prediction.Models;

namespace Game.Battle.Prediction.Data
{
	public struct TimelineEntityData
	{
		public int EntityId;

		public float MaxSpeed;

		public float Radius;

		public Vector3 Position;

		public TimelineTimeOffsetTargetModel TimeOffsetTarget;

		public TimelineTimeOffsetModel TimeOffset;

		public long LatestSnapshotStateTs;
	}
}

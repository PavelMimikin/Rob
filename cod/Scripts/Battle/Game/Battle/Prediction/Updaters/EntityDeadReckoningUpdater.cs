using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.Time;
using Core.Updater;
using Game.Battle.Prediction.Models;
using Models.Models.VehicleTransform;
using Models.Models.Velocity;
using Models.Timeline;
using Models.Timeline.Data.Internal;

namespace Game.Battle.Prediction.Updaters
{
	public class EntityDeadReckoningUpdater<T> : IUpdater where T : struct
	{
		private readonly EntityDeadReckoningModel _deadReckoningModel;

		private readonly TimelineTimeOffsetModel _timeOffsetModel;

		private readonly TimelineSnapshotsData<T> _snapshots;

		private readonly TimelineExtrapolationsData<T> _extrapolations;

		private readonly TimelineDelegates.Interpolation<T> _interpolation;

		private readonly TimelineDelegates.CastToPhysicsBodyData<T> _castToPhysicsBodyData;

		private readonly TimeModel _time;

		private long _prevTs;

		public EntityDeadReckoningUpdater(EntityDeadReckoningModel deadReckoningModel, TimelineTimeOffsetModel timeOffsetModel, TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, TimelineDelegates.Interpolation<T> interpolation, TimelineDelegates.CastToPhysicsBodyData<T> castToPhysicsBodyData, TimeModel time, VehicleTransformModel transformModel, VelocityModel angularVelocity, VelocityModel linearVelocity)
		{
		}

		public void Update()
		{
		}

		private void UpdateDeadReckoningState(EntityDeadReckoningModel model, long prevTs, [In][IsReadOnly] ref PhysicsBodyTimelineData prevData, long nextTs, [In][IsReadOnly] ref PhysicsBodyTimelineData nextData)
		{
		}

		private void RecalculateDeadReckoningStateByPrevTs(EntityDeadReckoningModel model, long prevTs, [In][IsReadOnly] ref PhysicsBodyTimelineData prevData)
		{
		}

		private void RecalculateDeadReckoningStateByNextTs(EntityDeadReckoningModel model, long nextTs, [In][IsReadOnly] ref PhysicsBodyTimelineData nextData)
		{
		}

		[Conditional("DEVELOP")]
		private void AssertDeadReckoningUpdateNextTsBlend(float blend)
		{
		}
	}
}

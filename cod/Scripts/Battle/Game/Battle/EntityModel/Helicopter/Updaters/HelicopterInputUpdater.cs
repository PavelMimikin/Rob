using Core.Updater;
using Game.Battle.EntityModel.Helicopter.Models;
using Game.Battle.Prediction.Models;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace Game.Battle.EntityModel.Helicopter.Updaters
{
	public class HelicopterInputUpdater : IUpdater
	{
		private readonly HelicopterThrustInputClientModel _thrustInputClientModel;

		private readonly TimelineTimeOffsetModel _timelineTimeOffset;

		private readonly TimelineSnapshotsData<HelicopterTimelineData> _timelineSnapshots;

		private readonly TimelineExtrapolationsData<HelicopterTimelineData> _timelineExtrapolations;

		public HelicopterInputUpdater(HelicopterThrustInputClientModel thrustInputClientModel, TimelineTimeOffsetModel timelineTimeOffset, TimelineSnapshotsData<HelicopterTimelineData> timelineSnapshots, TimelineExtrapolationsData<HelicopterTimelineData> timelineExtrapolations)
		{
		}

		public void Update()
		{
		}

		private float GetServerThrustInput(long ts)
		{
			return 0f;
		}
	}
}

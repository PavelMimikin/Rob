using Core.Updater;
using Game.Battle.EntityModel.Helicopter.Models;
using Game.Battle.Prediction.Models;
using Models.Models.VehicleEngine;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;
using UnityEngine;

namespace Game.Battle.EntityModel.Helicopter.Updaters
{
	public class HelicopterEngineSpeedUpdater : IUpdater
	{
		private readonly HelicopterEngineClientModel _engineClientModel;

		private readonly VehicleEngineModel _engineServerModel;

		private readonly TimelineTimeOffsetModel _timelineTimeOffset;

		private readonly TimelineSnapshotsData<HelicopterTimelineData> _timelineSnapshots;

		private readonly TimelineExtrapolationsData<HelicopterTimelineData> _timelineExtrapolations;

		private readonly AnimationCurve _engineSpeedCurve;

		public HelicopterEngineSpeedUpdater(HelicopterEngineClientModel engineClientModel, VehicleEngineModel engineServerModel, TimelineTimeOffsetModel timelineTimeOffset, TimelineSnapshotsData<HelicopterTimelineData> timelineSnapshots, TimelineExtrapolationsData<HelicopterTimelineData> timelineExtrapolations, AnimationCurve engineSpeedCurve)
		{
		}

		public void Update()
		{
		}

		private float GetServerNormalizedSpeed(long ts)
		{
			return 0f;
		}
	}
}

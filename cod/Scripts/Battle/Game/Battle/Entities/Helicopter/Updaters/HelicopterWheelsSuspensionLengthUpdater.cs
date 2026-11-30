using Core.Updater;
using Game.Battle.EntityModel.Helicopter.Models;
using Game.Battle.Prediction.Models;
using Models.Models.HelicopterWheels;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace Game.Battle.Entities.Helicopter.Updaters
{
	public class HelicopterWheelsSuspensionLengthUpdater : IUpdater
	{
		private readonly HelicopterClientModel _clientModel;

		private readonly HelicopterWheelsModel _wheelsModel;

		private readonly TimelineSnapshotsData<HelicopterTimelineData> _snapshotsModel;

		private readonly TimelineExtrapolationsData<HelicopterTimelineData> _extrapolationModel;

		private readonly TimelineTimeOffsetModel _timeOffset;

		public HelicopterWheelsSuspensionLengthUpdater(HelicopterClientModel clientModel, HelicopterWheelsModel wheelsModel, TimelineSnapshotsData<HelicopterTimelineData> snapshotsModel, TimelineExtrapolationsData<HelicopterTimelineData> extrapolationModel)
		{
		}

		public void Update()
		{
		}
	}
}

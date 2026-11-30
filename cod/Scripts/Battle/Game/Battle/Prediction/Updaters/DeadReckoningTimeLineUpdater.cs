using ClientCore.DataTickModel;
using ClientCore.Prediction;
using ClientCore.Time;
using Core.Updater;
using Framework.Core.Collections;
using Models.Models.Car;
using Models.Models.Grenade;
using Models.Models.Helicopter;
using Models.Models.KinematicObjectsController;
using Models.Models.TimelineDataModel;
using Models.Timeline;
using Models.Timeline.Data.Internal;

namespace Game.Battle.Prediction.Updaters
{
	public class DeadReckoningTimeLineUpdater : IUpdater
	{
		private readonly ReadOnly.Dictionary<int, CarModel> _cars;

		private readonly ReadOnly.Dictionary<int, HelicopterModel> _helicopters;

		private readonly ReadOnly.Dictionary<int, KinematicObjectsControllerModel> _kinematicObjectsControllers;

		private readonly ReadOnly.Dictionary<int, GrenadeModel> _grenades;

		private readonly TimeModel _time;

		private readonly IDataTickModel _dataTickModel;

		private readonly PredictionSimulationModel _predictionSimulationModel;

		private long _lastSimulatedTickIndex;

		private long _lastDataTickIndex;

		private const int _externalSnapshotsBuffer = 10;

		public DeadReckoningTimeLineUpdater(ReadOnly.Dictionary<int, CarModel> cars, ReadOnly.Dictionary<int, HelicopterModel> helicopters, ReadOnly.Dictionary<int, KinematicObjectsControllerModel> kinematicObjectsControllers, ReadOnly.Dictionary<int, GrenadeModel> grenades, TimeModel time, IDataTickModel dataTickModel, PredictionSimulationModel predictionSimulationModel)
		{
		}

		public void Update()
		{
		}

		private void HandleNewSimulatedTick<T>(TimelineSnapshotsData<T> snapshots) where T : struct
		{
		}

		private void HandleNewDataFromServer<T>(int entityId, ITimelineDataModel<T> timelineData, TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, TimelineDelegates.Interpolation<T> interpolation, TimelineDelegates.ErrorCorrectionInterpolation<T> errorCorrectionInterpolation, TimelineDelegates.CalculateErrorType<T> calculateErrorType, bool isWarped) where T : struct
		{
		}
	}
}

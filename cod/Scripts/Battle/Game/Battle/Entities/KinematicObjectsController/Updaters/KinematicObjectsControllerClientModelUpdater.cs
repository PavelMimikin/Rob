using System;
using ClientCore.Time;
using Core.Updater;
using Game.Battle.Entities.KinematicObjectsController.Models;
using Models.Models.KinematicObjectsController;
using Models.Models.KinematicObjectsControllerStateModel;
using Models.References.KinematicObject;
using Models.References.Location;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace Game.Battle.Entities.KinematicObjectsController.Updaters
{
	public class KinematicObjectsControllerClientModelUpdater : IUpdater
	{
		private readonly IKinematicObjectsControllerStateModel _serverStateModel;

		private readonly KinematicObjectsControllerDescription _description;

		private readonly TimelineSnapshotsData<KinematicObjectsControllerTimelineData> _timelineSnapshots;

		private readonly TimelineExtrapolationsData<KinematicObjectsControllerTimelineData> _timelineExtrapolations;

		private readonly KinematicObjectsControllerClientModel _kinematicObjectsControllerClientModel;

		private readonly KinematicObjectsControllerNormalizedPositionModel _normalizedPositionModel;

		private readonly TimeModel _timeModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private const float _normalizedPositionLerpSpeedModifier = 2f;

		private const float _normalizedPositionStartLerpTreshold = 0.75f;

		private const float _normalizedPositionStopLerpEps = 0.01f;

		private readonly float _normalizedPositionMaxChangeSpeed;

		private readonly long _normalizedPositionLerpMaxDuration;

		private readonly bool _isLocationKinematicObjectsController;

		public KinematicObjectsControllerClientModelUpdater(KinematicObjectsControllerModel kinematicObjectsControllerModel, KinematicObjectsControllerClientModel kinematicObjectsControllerClientModel, TimeModel timeModel, IBattleEntitiesModel battleEntitiesModel, LocationDescription locationDescription)
		{
		}

		public void Update()
		{
		}

		private ValueTuple<float, KinematicObjectMovementStateDescription> CalculateTargetNormalizedPositionAndState(long ts)
		{
			return default(ValueTuple<float, KinematicObjectMovementStateDescription>);
		}

		private ValueTuple<bool, long> GetLerpState(bool previousIsLerpStateActive, long previousLerpStateEndTs, long drawTs, float previousNormalizedPosition, float targetNormalizedPosition)
		{
			return default(ValueTuple<bool, long>);
		}

		private float CalculateNormalizedPosition(bool isLerpStateActive, float previousNormalizedPosition, float targetNormalizedPosition)
		{
			return 0f;
		}
	}
}

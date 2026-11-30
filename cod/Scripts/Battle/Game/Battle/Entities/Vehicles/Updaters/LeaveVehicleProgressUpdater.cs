using Core.Updater;
using Framework.Core.Now;
using Game.Global.UI;
using Game.Targets;
using Models.Models.PredictionExtraTime;

namespace Game.Battle.Entities.Vehicles.Updaters
{
	public class LeaveVehicleProgressUpdater : IUpdater
	{
		private readonly GlobalInputHoldModel _inputHoldModel;

		private readonly TargetModel _inVehicleTargetModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private readonly PredictionExtraTimeModel _predictionExtraTimeModel;

		private readonly float _minProgressByDefault;

		private readonly float _minProgressInConflictWithTargetSystem;

		private float _progress;

		public LeaveVehicleProgressUpdater(GlobalInputHoldModel inputHoldModel, TargetModel inVehicleTargetModel, IBattleEntitiesModel battleEntitiesModel, INow now, PredictionExtraTimeModel predictionExtraTimeModel)
		{
		}

		public void Update()
		{
		}
	}
}

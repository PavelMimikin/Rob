using ClientCore.DataTickModel;
using ClientCore.Prediction;
using ClientCore.Time;
using Core.Updater;
using Models.Models.PhysicsScene;

namespace Game.Battle
{
	public class PhysicsSceneEntitiesUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly TimeModel _time;

		private readonly PredictionSimulationModel _predictionSimulationModel;

		private readonly IDataTickModel _dataTickModel;

		private long _lastSimulatedTickIndex;

		private long _lastDataTickIndex;

		public PhysicsSceneEntitiesUpdater(IBattleEntitiesModel battleEntitiesModel, PhysicsSceneModel physicsSceneModel, TimeModel time, PredictionSimulationModel predictionSimulationModel, IDataTickModel dataTickModel)
		{
		}

		public void Update()
		{
		}
	}
}

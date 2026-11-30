using Core.Updater;
using Game.Battle.Entities.Vehicles.Models;
using Game.Battle.Entities.Vehicles.Stats.Models;
using Game.Battle.EntityModel.Vehicles.Stats.Views;
using Models.Models.PhysicsScene;

namespace Game.Battle.EntityModel.Vehicles.Stats.Updaters
{
	public class VehicleStatsUpdater : IUpdater
	{
		private readonly VehicleStatsDebugView _view;

		private readonly VehicleStatsModel _model;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly VehiclesClientModel _vehicles;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private bool _isInsideVehicle;

		public VehicleStatsUpdater(VehicleStatsDebugView view, VehicleStatsModel model, IBattleEntitiesModel battleEntitiesModel, VehiclesClientModel vehicles, PhysicsSceneModel physicsSceneModel)
		{
		}

		public void Update()
		{
		}
	}
}

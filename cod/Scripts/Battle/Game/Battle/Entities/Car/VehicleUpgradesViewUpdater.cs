using Core;
using Core.Updater;
using Game.Battle.EntityModel.Car;
using Game.Global;
using Game.Targets;
using Models.Models.PlotCarModel;

namespace Game.Battle.Entities.Car
{
	public class VehicleUpgradesViewUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public VehicleUpgradesViewUpdater(GlobalModel globalModel, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, int entityId, CarEntityModel carModel, PlotCarModel plotCarModel, CarEntityView carEntityView, ITargetSubsystem targetSubsystem, BattleScreenContent content, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}

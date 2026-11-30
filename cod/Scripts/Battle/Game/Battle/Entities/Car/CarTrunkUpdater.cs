using Core;
using Core.Updater;
using Game.Battle.Entities.Car.Models;
using Game.Battle.EntityModel.Car;
using Game.Common;
using Game.Global;
using Game.Targets;
using Models.Models.BreachStateEntity;
using Models.Models.PlotCarModel;

namespace Game.Battle.Entities.Car
{
	public class CarTrunkUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public CarTrunkUpdater(GlobalModel globalModel, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, IPlotCarModel plotCarModel, CarEntityModel carModel, BreachStateEntityModel breachStateEntityModel, CarInventoryModel carInventoryModel, CarEntityView view, ITargetSubsystem targetSubsystem, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}

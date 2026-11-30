using ClientCore.Models.BattleEntityDataModels;
using ClientCore.Time;
using Core;
using Core.Updater;

namespace Game.Battle.EntityModel.Car
{
	public class CarEntityModelUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		private readonly IUpdater _carSlidingSpeedUpdater;

		public CarEntityModelUpdater(CarEntityModel entityModel, IBattleEntityDataModels battleEntityDataModels, TimeModel time, BattleScreenContent content, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}

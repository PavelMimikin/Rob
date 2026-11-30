using Core.Updater;
using Game.Battle.EntityModel.Car;

namespace Game.Battle.Entities.Car
{
	public class CarPlayerIsInsideUpdater : IUpdater
	{
		private readonly CarEntityModel _carEntityModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public CarPlayerIsInsideUpdater(CarEntityModel carEntityModel, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}

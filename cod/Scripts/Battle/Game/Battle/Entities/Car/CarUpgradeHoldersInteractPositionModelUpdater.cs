using Core.Updater;
using Models.Models.Car;
using Models.Models.InteractPosition;

namespace Game.Battle.Entities.Car
{
	public class CarUpgradeHoldersInteractPositionModelUpdater : IUpdater
	{
		private readonly InteractPositionModel _positionHoodModel;

		private readonly InteractPositionModel _positionUndercarriageModel;

		private readonly CarModel _serverModel;

		public CarUpgradeHoldersInteractPositionModelUpdater(CarModel serverModel, InteractPositionModel positionHoodModel, InteractPositionModel positionUndercarriageModel)
		{
		}

		public void Update()
		{
		}
	}
}

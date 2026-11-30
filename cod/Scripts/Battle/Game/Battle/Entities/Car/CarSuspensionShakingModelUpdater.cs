using ClientCore.Models.BattleEntityDataModels;
using Game.Battle.Car;
using Game.Battle.ContactType;
using Game.Battle.Entities.Car.Models;
using Game.Battle.EntityModel.Car;
using Game.Battle.EntityModel.Car.Wheel;
using Models.References.Vehicle;

namespace Game.Battle.Entities.Car
{
	public class CarSuspensionShakingModelUpdater : LODUpdater
	{
		private const float _limit = 100000f;

		private readonly CarEntityModel _carModel;

		private readonly SurfaceTypeViewDescriptions _surfaceTypeViewDescriptions;

		private readonly CarViewDescriptions _cars;

		private readonly IBattleEntityDataModels _dataModels;

		private readonly float _noiseYCoord;

		private readonly CarClientModel _clientModel;

		private readonly int _wheelsCount;

		private readonly VehicleWheelDescription[] _wheelDescriptions;

		private readonly CarWheelClientData[] _wheelClientData;

		private readonly CarWheelModel[] _wheelClientModel;

		private readonly CarAxleClientModel[] _axles;

		public CarSuspensionShakingModelUpdater(CarEntityModel carModel, IBattleEntityDataModels dataModels, SurfaceTypeViewDescriptions surfaceTypeViewDescriptions, CarViewDescriptions cars)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}

		private void UpdateWheel(VehicleWheelDescription wheelDescription, CarWheelClientData carWheelClientData, CarWheelModel clientWheelModel, CarAxleClientModel axle)
		{
		}
	}
}

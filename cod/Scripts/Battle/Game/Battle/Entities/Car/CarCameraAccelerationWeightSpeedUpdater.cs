using Cinemachine;
using Core.Updater;
using Game.Battle.Car;
using Game.Battle.Cars;
using Game.Battle.Entities.Vehicles.Models;
using Game.Battle.EntityModel.Player;
using Models.Models.BattleCharacterStateModel;
using Models.Models.InVehicle;

namespace Game.Battle.Entities.Car
{
	public class CarCameraAccelerationWeightSpeedUpdater : IUpdater
	{
		private const float _weightGrowSpeed = 1.25f;

		private const float _resultShift = 0.2f;

		private const float _dotMultiplier = 0.35f;

		private const float _dotShift = 0.6f;

		private readonly Cinemachine3rdPersonFollow _cameraFollow;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly InVehicleModel _inVehicleModel;

		private readonly VehiclesClientModel _vehiclesModel;

		private readonly CarViewDescriptions _carViewDescriptions;

		private readonly PlayerClientModel _playerClientModel;

		private readonly CarCameraView _carCameraView;

		private float _speed;

		private float _weight;

		public CarCameraAccelerationWeightSpeedUpdater(IBattleCharacterStateModel stateModel, InVehicleModel inVehicleModel, VehiclesClientModel vehiclesModel, CarViewDescriptions carViewDescriptions, CarCameraView carCameraView, PlayerClientModel playerClientModel)
		{
		}

		public void Update()
		{
		}
	}
}

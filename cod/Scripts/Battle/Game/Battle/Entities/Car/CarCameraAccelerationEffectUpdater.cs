using Cinemachine;
using Core;
using Core.Updater;
using Game.Battle.Car;
using Game.Battle.Cars;
using Game.Battle.Entities.Vehicles.Models;
using Game.Battle.EntityModel.Player;
using Models.Models.BattleCharacterStateModel;
using Models.Models.InVehicle;

namespace Game.Battle.Entities.Car
{
	public class CarCameraAccelerationEffectUpdater : IUpdater
	{
		private const float _weightGrowSpeed = 1.25f;

		private readonly Cinemachine3rdPersonFollow _cameraFollow;

		private readonly CinemachineVirtualCamera _carCamera;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly InVehicleModel _inVehicleModel;

		private readonly VehiclesClientModel _vehiclesModel;

		private readonly CarViewDescriptions _carViewDescriptions;

		private readonly PlayerEntityModel _playerEntityModel;

		private readonly float _startDistance;

		private readonly float _minFov;

		private readonly float _minHand;

		private readonly float _cameraOutOfCarDistanceDecreaseSpeed;

		private readonly float _cameraOutOfCarFovDecreaseSpeed;

		private readonly float _cameraOutOfCarHandDecreaseSpeed;

		private readonly CarCameraView _carCameraView;

		public CarCameraAccelerationEffectUpdater(IBattleCharacterStateModel stateModel, InVehicleModel inVehicleModel, VehiclesClientModel vehiclesModel, CarViewDescriptions carViewDescriptions, IRegisterDisposable registerDisposable, CarCameraView carCameraView, PlayerEntityModel playerEntityModel)
		{
		}

		public void Update()
		{
		}
	}
}

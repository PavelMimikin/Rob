using Cinemachine;
using Core.Updater;
using Game.Battle.Car;
using Game.Battle.Cars;
using Game.Battle.EntityModel.Helicopter;
using Game.Battle.EntityModel.Player;
using Models.Models.InVehicle;

namespace Game.Battle.Entities.Player.Rotation.Updaters
{
	public class LimitCameraAngleUpdater : IUpdater
	{
		private readonly PlayerRotationInputModel _rotationInputModel;

		private readonly InVehicleModel _playerInVehicleModel;

		private readonly HelicopterViewDescriptions _helicopterViewDescriptions;

		private readonly CarViewDescriptions _carViewDescriptions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly Cinemachine3rdPersonFollow _cameraFollow;

		private const float _dampTime = 1f;

		private const float _dampTimeOnVehicleBound = 0.3f;

		public LimitCameraAngleUpdater(PlayerRotationInputModel rotationInputModel, InVehicleModel playerInVehicleModel, HelicopterViewDescriptions helicopterViewDescriptions, CarViewDescriptions carViewDescriptions, IBattleEntitiesModel battleEntitiesModel, CarCameraView carCamera)
		{
		}

		public void Update()
		{
		}

		private void GetThresholds(out float topThreshold, out float bottomThreshold, out float dampTime)
		{
			topThreshold = default(float);
			bottomThreshold = default(float);
			dampTime = default(float);
		}
	}
}

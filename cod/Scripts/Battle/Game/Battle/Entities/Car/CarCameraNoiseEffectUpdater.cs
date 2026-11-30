using Cinemachine;
using Core;
using Core.Updater;
using Game.Battle.Car;
using Game.Battle.Cars;
using Game.Battle.Entities.Grenade;
using Game.Battle.Entities.Player.LandingCameraShake;
using Game.Battle.Entities.Vehicles.Models;
using Game.Battle.EntityModel.Player;
using Game.Battle.GrenadeExplosion;
using Game.Battle.PlayerCameraType;
using Models.Models.BattleCharacterStateModel;
using Models.Models.InVehicle;

namespace Game.Battle.Entities.Car
{
	public class CarCameraNoiseEffectUpdater : IUpdater
	{
		private const float _weightGrowSpeed = 1.25f;

		private readonly CinemachineBasicMultiChannelPerlin _cameraMultiChannelPerlin;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly InVehicleModel _inVehicleModel;

		private readonly VehiclesClientModel _vehiclesModel;

		private readonly CarViewDescriptions _carViewDescriptions;

		private readonly PlayerCameraTypeModel _playerCameraTypeModel;

		private readonly GrenadeViewDescriptions _grenadeViewDescriptions;

		private readonly PlayerCameraViewDescriptions _playerCameraViewDescriptions;

		private readonly GrenadeCameraShakingModel _grenadeCameraShakingModel;

		private readonly CarLandingCameraShakeModel _carLandingCameraShakeModel;

		private readonly PlayerClientModel _playerClientModel;

		private readonly float _cameraOutOfNoiseAmplitudeGain;

		private readonly float _cameraOutOfNoiseFrequencyGain;

		private readonly float _minNoiseAmplitudeGain;

		private readonly float _minNoiseFrequencyGain;

		private float _speed;

		private readonly NoiseSettings _defaultNoise;

		private readonly NoiseSettings _explosionNoise;

		private readonly NoiseSettings _landingNoise;

		public CarCameraNoiseEffectUpdater(IBattleCharacterStateModel stateModel, InVehicleModel inVehicleModel, VehiclesClientModel vehiclesModel, CarViewDescriptions carViewDescriptions, IRegisterDisposable registerDisposable, PlayerCameraTypeModel playerCameraTypeModel, GrenadeViewDescriptions grenadeViewDescriptions, PlayerCameraViewDescriptions playerCameraViewDescriptions, GrenadeCameraShakingModel grenadeCameraShakingModel, CarCameraView carCameraView, CarLandingCameraShakeModel carLandingCameraShakeModel, PlayerClientModel playerClientModel)
		{
		}

		public void Update()
		{
		}

		private void TakeCameraPerlin(out float amplitudeGain, out float frequencyGain, out NoiseSettings noiseSettings)
		{
			amplitudeGain = default(float);
			frequencyGain = default(float);
			noiseSettings = null;
		}
	}
}

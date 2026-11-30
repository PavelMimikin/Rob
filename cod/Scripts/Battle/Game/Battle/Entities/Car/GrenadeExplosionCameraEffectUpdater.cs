using Cinemachine;
using Core;
using Core.Updater;
using Game.Battle.Entities.Grenade;
using Game.Battle.GrenadeExplosion;
using Game.Battle.PlayerCameraType;

namespace Game.Battle.Entities.Car
{
	public class GrenadeExplosionCameraEffectUpdater : IUpdater
	{
		private readonly CinemachineBasicMultiChannelPerlin _cameraMultiChannelPerlin;

		private readonly PlayerCameraTypeModel _playerCameraTypeModel;

		private readonly GrenadeViewDescriptions _grenadeViewDescriptions;

		private readonly GrenadeCameraShakingModel _grenadeCameraShakingModel;

		private readonly float _defaultNoiseAmplitudeGain;

		private readonly float _defaultNoiseFrequencyGain;

		private readonly NoiseSettings _defaultNoise;

		private readonly NoiseSettings _explosionNoise;

		private readonly CameraType _cameraType;

		public GrenadeExplosionCameraEffectUpdater(IRegisterDisposable registerDisposable, PlayerCameraTypeModel playerCameraTypeModel, GrenadeViewDescriptions grenadeViewDescriptions, GrenadeCameraShakingModel grenadeCameraShakingModel, CinemachineVirtualCamera camera, CameraType cameraType)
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

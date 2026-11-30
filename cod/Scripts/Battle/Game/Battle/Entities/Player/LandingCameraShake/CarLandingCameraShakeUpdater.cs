using Cinemachine;
using Core;
using Core.Updater;

namespace Game.Battle.Entities.Player.LandingCameraShake
{
	public class CarLandingCameraShakeUpdater : IUpdater
	{
		private const float _minGain = 0f;

		private readonly CarLandingCameraShakeModel _carLandingCameraShakeModel;

		private readonly PlayerCameraViewDescriptions _playerCameraViewDescriptions;

		private readonly CinemachineBasicMultiChannelPerlin _perlin;

		private readonly CinemachineVirtualCamera _carCamera;

		private readonly Cinemachine3rdPersonFollow _carCameraFollow;

		private readonly float _fieldOfView;

		private readonly float _cameraDistance;

		private readonly float _verticalArmLength;

		private bool _isCameraShaking;

		private float _endTs;

		public CarLandingCameraShakeUpdater(CarLandingCameraShakeModel carLandingCameraShakeModel, BattleScreenView battleScreenView, PlayerCameraViewDescriptions playerCameraViewDescriptions, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateCamera()
		{
		}
	}
}

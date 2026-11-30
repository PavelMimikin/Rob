using Cinemachine;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterController;
using Models.Models.Sprint;

namespace Game.Battle.EntityModel.Player
{
	public class SprintCameraShakeUpdater : IUpdater
	{
		private readonly SprintModel _sprint;

		private readonly CinemachineVirtualCamera _sprintCamera;

		private readonly CharacterControllerModel _character;

		private readonly CinemachineBasicMultiChannelPerlin _perlin;

		private readonly PlayerRotationInputModel _rotationInput;

		private readonly CharacterVelocityModel _velocityModel;

		private readonly IBattleCharacterStateModel _stateModel;

		private bool _isSprinting;

		private float _amplitudeFactor;

		private float _fovFactor;

		private readonly float _maxAmplitudeGain;

		private readonly float _maxFov;

		private readonly float _minFov;

		private const float MinVelocityLen = 0.1f;

		private const float NoiseChangeSpeed = 6f;

		private const float FovChangeSpeed = 3.5f;

		public SprintCameraShakeUpdater(SprintModel sprint, CharacterControllerModel character, PlayerRotationInputModel rotationInput, CharacterVelocityModel velocityModel, IBattleCharacterStateModel stateModel, BattleScreenView battleScreenView)
		{
		}

		public void Update()
		{
		}
	}
}

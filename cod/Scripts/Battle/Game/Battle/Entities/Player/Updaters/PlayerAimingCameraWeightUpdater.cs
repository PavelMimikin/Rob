using CinemachineTPSO;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.AimState;
using Models.References;

namespace Game.Battle.Entities.Player.Updaters
{
	public class PlayerAimingCameraWeightUpdater : IUpdater
	{
		private const float _dampingResetSpeed = 1f;

		private readonly CinemachineAimingCameraFollow _aimingCameraFollow;

		private readonly CharacterAimingModel _aimingModel;

		private readonly AimStateModel _aimState;

		private readonly float _maxStep;

		private readonly float _defaultIntoDamping;

		private float _enteringBeginWeight;

		private AimStateDescription _oldState;

		public PlayerAimingCameraWeightUpdater(CinemachineAimingCameraFollow aimingCameraFollow, CharacterAimingModel aimingModel, AimStateModel aimState, float minimalAimingOutTime)
		{
		}

		public void Update()
		{
		}
	}
}

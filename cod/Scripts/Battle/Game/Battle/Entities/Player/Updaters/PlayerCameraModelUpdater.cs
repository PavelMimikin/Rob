using Core.Updater;
using Game.Battle.Entities.Player.Models;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Crouch;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Models.Models.PrimitiveModel;
using Models.Models.WeaponModel;
using Models.References;
using Models.References.Character;

namespace Game.Battle.Entities.Player.Updaters
{
	public class PlayerCameraModelUpdater : IUpdater
	{
		private readonly IMovementModel _movementModel;

		private readonly CharacterAimingModel _aimingModel;

		private readonly CharacterCrouchModel _crouch;

		private readonly BattleCharacterConfig _config;

		private readonly PlayerCameraModel _camera;

		private readonly IWeaponModel _weapon;

		private readonly IPrimitiveModel<AimModeDescription> _aimModeModel;

		private readonly PlayerCameraViewDescriptions _cameraViewDescription;

		private readonly IPrimitiveModel<bool> _isLeftShoulderView;

		private float _shoulderSwitchTime;

		private bool _isLeftShoulder;

		public PlayerCameraModelUpdater(IMovementModel movementModel, CharacterAimingModel aimingModel, CharacterCrouchModel crouch, BattleCharacterConfig config, PlayerCameraModel camera, IWeaponModel weapon, IPrimitiveModel<AimModeDescription> aimModeModel, PlayerCameraViewDescriptions cameraViewDescription, IPrimitiveModel<bool> isLeftShoulderView)
		{
		}

		public void Update()
		{
		}

		private void UpdateFollowPosition()
		{
		}

		private void UpdateShoulderSwitchProgress()
		{
		}
	}
}

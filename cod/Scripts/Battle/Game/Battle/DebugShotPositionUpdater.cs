using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Crouch;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.EntityModel.Player;
using Models.Models.Health;
using Models.Models.PrimitiveModel;
using Models.Models.WeaponModel;
using Models.References;

namespace Game.Battle
{
	public class DebugShotPositionUpdater : IUpdater
	{
		private readonly DebugShotPositionView _view;

		private readonly IWeaponModel _weapon;

		private readonly PlayerRotationInputModel _rotationInputModel;

		private readonly SetMovementModel _movementModel;

		private readonly CharacterCrouchModel _crouchModel;

		private readonly HealthModel _healthModel;

		private readonly IPrimitiveModel<AimModeDescription> _aimModeModel;

		public DebugShotPositionUpdater(DebugShotPositionView view, IWeaponModel weapon, PlayerRotationInputModel rotationInputModel, SetMovementModel movementModel, CharacterCrouchModel crouchModel, HealthModel healthModel, IPrimitiveModel<AimModeDescription> aimModeModel)
		{
		}

		public void Update()
		{
		}
	}
}

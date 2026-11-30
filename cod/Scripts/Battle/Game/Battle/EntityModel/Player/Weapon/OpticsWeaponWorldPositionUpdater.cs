using CinemachineTPSO;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Crouch;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Models.Models.PrimitiveModel;
using Models.References;
using Models.References.Weapon;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Weapon
{
	public class OpticsWeaponWorldPositionUpdater : IUpdater
	{
		private readonly PlayerRotationInputModel _rotationInputModel;

		private readonly Transform _transform;

		private readonly WeaponDescription _weaponDescription;

		private readonly IMovementModel _movementModel;

		private readonly CharacterCrouchModel _crouchModel;

		private readonly CinemachineAimingCameraFollow _aimingFollow;

		private readonly IPrimitiveModel<AimModeDescription> _aimModeModel;

		public OpticsWeaponWorldPositionUpdater(PlayerRotationInputModel rotationInputModel, Transform transform, WeaponDescription weaponDescription, IMovementModel movementModel, CharacterCrouchModel crouchModel, CinemachineAimingCameraFollow aimingCameraFollow, IPrimitiveModel<AimModeDescription> aimModeModel)
		{
		}

		public void Update()
		{
		}
	}
}

using Cinemachine;
using CinemachineTPSO;
using Core.Updater;
using Game.Battle.Entities.Player.Models;
using Game.Battle.EntityModel.BattleCharacter.Crouch;
using Game.Battle.Equipment.Weapon;
using Models.Models.AimState;
using Models.Models.Aiming;
using Models.Models.PrimitiveModel;
using Models.Models.WeaponModel;
using Models.References;
using Models.References.Weapon;

namespace Game.Battle.EntityModel.Player.Weapon
{
	public class PlayerWeaponCameraUpdater : IUpdater
	{
		private readonly CinemachineAimingCameraFollow _armedAimingCameraFollow;

		private readonly CinemachineVirtualCamera _armedCamera;

		private readonly IWeaponModel _weapon;

		private readonly AimStateModel _aimStateModel;

		private readonly WeaponViewDescriptions _viewDescriptions;

		private readonly CharacterCrouchModel _crouchModel;

		private readonly PlayerCameraModel _playerCameraModel;

		private readonly AimingModel _aiming;

		private readonly PlayerCameraViewDescriptions _playerCameraViewDescriptions;

		private readonly IPrimitiveModel<AimModeDescription> _aimModeModel;

		private readonly IPrimitiveModel<bool> _isLeftShoulderView;

		private WeaponDescription _oldWeapon;

		private readonly float _maxStep;

		private bool _isAimed;

		private bool _usesOptics;

		public PlayerWeaponCameraUpdater(CinemachineVirtualCamera armedCamera, IWeaponModel weapon, AimStateModel aimStateModel, WeaponViewDescriptions viewDescriptions, CharacterCrouchModel crouchModel, PlayerCameraModel playerCameraModel, AimingModel aiming, PlayerCameraViewDescriptions playerCameraViewDescriptions, IPrimitiveModel<AimModeDescription> aimModeModel, IPrimitiveModel<bool> isLeftShoulderView, float aimModeSwitchTime)
		{
		}

		public void Update()
		{
		}

		private void SetupAimedCamera(WeaponDescription weapon)
		{
		}

		private bool GetUsesOptics()
		{
			return false;
		}
	}
}

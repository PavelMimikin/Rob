using Cinemachine;
using CinemachineTPSO;
using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Shoot;
using Game.Battle.Entities.BattleCharacter.Weapon.Models;
using Game.Battle.Equipment.Weapon;
using IK;

namespace Game.Battle.Entities.Player.Camera
{
	public class CameraAnimationUpdater : IUpdater
	{
		private readonly CinemachineVirtualCamera _armedCamera;

		private readonly CinemachineAimingCameraFollow _aimingCameraFollow;

		private readonly CinemachineCameraOffset _armedCameraOffset;

		private readonly AnimationIKView _animationView;

		private readonly CharacterFireModel _fireModel;

		private readonly SelectedWeaponModel _selectedWeaponModel;

		private float _deltaFovArmed;

		private float _deltaFovAimed;

		private float _deltaDutchArmed;

		private float _cachedFovArmed;

		private float _cachedFovAimed;

		private float _cachedDutchArmed;

		private float _shotFovTarget;

		private float _shotFovCurrent;

		private float _shotFovVelocity;

		private float _shotFovAttackTime;

		private float _shotFovAttackEndTs;

		private float _shotFovDecayTime;

		private float _rollKickTarget;

		private float _rollKickCurrent;

		private float _rollKickVelocity;

		private float _rollKickAttackTime;

		private float _rollKickAttackEndTs;

		private float _rollKickDecayTime;

		public CameraAnimationUpdater(CinemachineVirtualCamera armedCamera, AnimationIKView animationView, CharacterFireModel fireModel, SelectedWeaponModel selectedWeaponModel)
		{
		}

		public void Update()
		{
		}

		private void ResolveShotAnimations()
		{
		}

		private void ResolveFovAttack(WeaponShotCameraViewDescription description)
		{
		}

		private void ResolveRollKick(WeaponShotCameraViewDescription description)
		{
		}

		private void UpdateFovAttack()
		{
		}

		private void UpdateFovDecay()
		{
		}

		private void UpdateRollAttack()
		{
		}

		private void UpdateRollDecay()
		{
		}

		private void RollbackFov(float delta, float cachedValue, CinemachineVirtualCamera camera)
		{
		}

		private void RollbackFov(float delta, float cachedValue, CinemachineAimingCameraFollow camera)
		{
		}

		private void RollbackDutch(float delta, float cachedValue, CinemachineVirtualCamera camera)
		{
		}
	}
}

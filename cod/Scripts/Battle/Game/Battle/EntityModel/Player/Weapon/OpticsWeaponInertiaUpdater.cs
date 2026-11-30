using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using Models.References;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Weapon
{
	public class OpticsWeaponInertiaUpdater : IUpdater
	{
		private readonly CharacterWeaponView _view;

		private readonly WeaponInertiaData _inertiaData;

		private readonly PlayerRotationInputModel _rotation;

		private readonly CharacterRelativeVelocityModel _relativeVelocity;

		private readonly IMovementModel _movementModel;

		private Vector2 _oldRotation;

		private Quaternion _inertia;

		private float _oldPositionY;

		private Vector3 _weaponRotation;

		private Quaternion _weaponQuaternion;

		private readonly WeaponViewData _weaponViewData;

		public OpticsWeaponInertiaUpdater(CharacterWeaponView view, WeaponInertiaData inertiaData, PlayerRotationInputModel rotation, CharacterRelativeVelocityModel relativeVelocity, IMovementModel movementModel, AimModeDescription aimMode)
		{
		}

		public void Update()
		{
		}
	}
}

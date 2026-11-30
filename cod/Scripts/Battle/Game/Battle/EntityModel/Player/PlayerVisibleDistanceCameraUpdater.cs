using Core;
using Core.Updater;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.EntityModel.Player.Weapon;
using Game.Battle.Equipment.ThrowableItem;
using Game.Battle.Equipment.UsableItem;
using Game.Battle.Equipment.Weapon;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using Models.Models.ItemActionProcess;
using Models.Models.PrimitiveModel;
using Models.Models.WeaponModel;
using Models.References;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerVisibleDistanceCameraUpdater : IUpdater
	{
		private readonly BattleCameraModel _cameraModel;

		private readonly BattleCharacterModel _battleCharacterModel;

		private readonly PlayerCameraViewDescriptions _playerCameraViewDescriptions;

		private readonly CharacterClientModel _characterClientModel;

		private readonly Transform _followTransform;

		private readonly IWeaponModel _weapon;

		private readonly WeaponViewDescriptions _weaponViewDescriptions;

		private readonly Transform _followCameraCloseToGround;

		private readonly Transform _followCameraKnockout;

		private readonly ItemActionProcessModel _itemActionProcessModel;

		private readonly SelectedItemModel _selectedItemModel;

		private readonly UsableItemViewDescriptions _usableItemViewDescriptions;

		private readonly ThrowableItemViewDescriptions _throwableItemViewDescriptions;

		private readonly Camera _camera;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly Transform _playerWeaponParent;

		private readonly IPrimitiveModel<AimModeDescription> _aimModeModel;

		private bool _isHidden;

		public PlayerVisibleDistanceCameraUpdater(BattleCameraModel cameraModel, BattleCharacterModel battleCharacterModel, BattleCharacterEntityView view, Transform followTransform, PlayerCameraViewDescriptions playerCameraViewDescriptions, CharacterClientModel characterClientModel, IWeaponModel weapon, IBattleCharacterStateModel stateModel, IRegisterDisposable registerDisposable, WeaponViewDescriptions weaponViewDescriptions, Transform followCameraCloseToGround, Transform followCameraKnockout, ItemActionProcessModel itemActionProcessModel, SelectedItemModel selectedItemModel, UsableItemViewDescriptions usableItemViewDescriptions, ThrowableItemViewDescriptions throwableItemViewDescriptions, Camera camera)
		{
		}

		public void Update()
		{
		}

		private bool IsHidden()
		{
			return false;
		}
	}
}

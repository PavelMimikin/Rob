using Core;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using Game.Battle.Equipment.Weapon;
using Models.Models.BattleCharacter;

namespace Game.Battle.Entities.BattleCharacter.Weapon
{
	public class SelectedWeaponInCharacterHandsUpdater : IUpdater
	{
		private const float _aimingPoseChangeSpeed = 10f;

		private const int _male = 0;

		private const int _female = 1;

		private readonly BattleCharacterEntityView _entityView;

		private readonly CharacterWeaponView _weaponView;

		private readonly WeaponViewDescription _weaponViewDescription;

		private readonly BattleCharacterModel _serverModel;

		private readonly CharacterClientModel _clientModel;

		private readonly BattleScreenView _battleScreenView;

		private bool _canShowWeapon;

		private bool _areLimbsEnabled;

		private float _aimingWeight;

		public SelectedWeaponInCharacterHandsUpdater(BattleCharacterEntityView entityView, CharacterWeaponView weaponView, WeaponViewDescription weaponViewDescription, BattleCharacterModel serverModel, CharacterClientModel clientModel, BattleScreenView battleScreenView, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void SetupCharacterWithWeapon()
		{
		}

		private void UpdateAimingPose()
		{
		}

		private void ApplyAimingWeight()
		{
		}

		private SexIKSet GetIKSet()
		{
			return default(SexIKSet);
		}

		private void DiscardCharacterWithWeapon()
		{
		}

		private void EnableArmedPoseComponents(bool isArmedPoseEnabled)
		{
		}
	}
}

using CinemachineTPSO;
using Core;
using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Weapon.Models;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using Game.Battle.EntityModel.Player.Weapon;
using Game.Battle.Equipment.Weapon;
using Game.Battle.ParticleUtility;
using Game.Battle.Ui.Aim.Sights;
using Game.Global;
using Models.Models.BattleCharacter;
using Models.Models.PublicId;
using Models.References.Weapon;

namespace Game.Battle.Entities.BattleCharacter.Weapon
{
	public class CharacterSelectedWeaponViewUpdater : IUpdater
	{
		private readonly BattleModel _battleModel;

		private readonly GlobalModel _globalModel;

		private readonly long _publicId;

		private readonly BattleScreenContent _content;

		private readonly BattleCharacterEntityView _entityView;

		private readonly BattleScreenView _battleScreenView;

		private readonly CharacterClientModel _clientModel;

		private readonly BattleCharacterModel _serverModel;

		private readonly SelectedItemModel _selectedItem;

		private readonly ParticleCollection _particleCollection;

		private readonly BattleCharacterViewDescription _battleCharacterViewDescription;

		private readonly PublicIdModel _globalModelPublicIdModel;

		private readonly AimSightsUiView _aimSightsUiView;

		private readonly CinemachineAimingCameraFollow _armedAimingCameraFollow;

		private readonly ParticleSpawner _particleSpawner;

		private readonly ParticleSpawnerLate _particleSpawnerLate;

		private readonly SelectedWeaponModel _selectedWeaponModel;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private IUpdater _updater;

		private IRegisterDisposable _disposable;

		private bool _isLoading;

		private BattleWeaponSkinModificationDescription _oldWeapon;

		public CharacterSelectedWeaponViewUpdater(BattleModel battleModel, GlobalModel globalModel, long publicId, BattleScreenContent content, BattleCharacterEntityView entityView, BattleScreenView battleScreenView, IRegisterDisposable characterDisposable, CharacterClientModel clientModel, BattleCharacterModel serverModel, SelectedWeaponModel selectedWeaponModel, ParticleCollection particleCollection, BattleCharacterViewDescription battleCharacterViewDescription, PublicIdModel globalModelPublicIdModel, AimSightsUiView aimSightsUiView, CinemachineAimingCameraFollow armedAimingCameraFollow)
		{
		}

		private WeaponDescription GetWeaponDescriptionBySkin(BattleWeaponSkinModificationDescription modification)
		{
			return null;
		}

		private WeaponViewDescription GetWeaponViewDescriptionBySkin(BattleWeaponSkinModificationDescription modification)
		{
			return null;
		}

		public void Update()
		{
		}

		private void SetupWeapon(CharacterWeaponView view, WeaponSkinDescription currentSkin, BattleWeaponSkinModificationDescription currentWeapon, WeaponDescription weapon, WeaponViewDescription weaponViewDescription)
		{
		}

		private BattleWeaponSkinModificationDescription GetCurrentWeapon(out WeaponSkinDescription skin)
		{
			skin = null;
			return null;
		}

		private bool NeedFirstPersonWeapon(WeaponViewDescription weaponViewDescription)
		{
			return false;
		}

		private bool IsLoaded(BattleWeaponSkinModificationDescription skin)
		{
			return false;
		}

		private void UpdateAnimatorBounds(CharacterWeaponView weaponView)
		{
		}
	}
}

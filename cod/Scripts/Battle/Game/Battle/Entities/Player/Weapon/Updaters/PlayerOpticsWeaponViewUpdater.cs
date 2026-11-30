using System.Collections.Generic;
using CinemachineTPSO;
using Core;
using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Weapon.Models;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using Game.Battle.Equipment.Weapon;
using Game.Battle.Ui.Aim.Sights;
using Game.Global;
using Models.Models.BattleCharacter;
using Models.References;
using Models.References.Weapon;

namespace Game.Battle.Entities.Player.Weapon.Updaters
{
	public class PlayerOpticsWeaponViewUpdater : IUpdater
	{
		private readonly CharacterClientModel _clientModel;

		private readonly BattleCharacterModel _serverModel;

		private readonly CharacterWeaponView _weaponView;

		private readonly AimSightsUiView _aimSightsUiView;

		private readonly Dictionary<AimModeDescription, WeaponAimViewDescription> _weaponAimDescriptions;

		private readonly IUpdater _updater;

		private bool _isVisible;

		public PlayerOpticsWeaponViewUpdater(BattleModel battleModel, GlobalModel globalModel, BattleScreenView battleScreenView, CharacterClientModel clientModel, BattleCharacterModel serverModel, BattleCharacterEntityView playerView, AimSightsUiView aimSightsUiView, CinemachineAimingCameraFollow cameraFollow, BattleWeaponSkinModificationDescription currentWeapon, WeaponDescription weaponDescription, WeaponViewDescription weaponViewDescription, WeaponViewDescriptions weaponViewDescriptions, SelectedWeaponModel selectedWeaponModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private bool IsVisible()
		{
			return false;
		}
	}
}

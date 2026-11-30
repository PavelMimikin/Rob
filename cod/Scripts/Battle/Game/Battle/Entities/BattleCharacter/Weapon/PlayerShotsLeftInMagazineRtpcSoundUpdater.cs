using AK.Wwise;
using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Weapon.Models;
using Game.Battle.EntityModel.Player.Weapon;
using Game.Battle.Equipment.Weapon;
using Models.Models.WeaponMagazine;
using Models.References.Weapon;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Weapon
{
	public class PlayerShotsLeftInMagazineRtpcSoundUpdater : IUpdater
	{
		private readonly RTPC _bulletsLeft;

		private readonly WeaponMagazineModel _weaponMagazine;

		private readonly SelectedItemModel _selectedItemModel;

		private readonly GameObject _emitter;

		private readonly SelectedWeaponModel _selectedWeaponModel;

		private int _oldAmmo;

		private WeaponDescription _weaponDescription;

		public PlayerShotsLeftInMagazineRtpcSoundUpdater(WeaponViewDescriptions viewDescriptions, WeaponMagazineModel weaponMagazine, SelectedItemModel selectedItemModel, GameObject emitter, SelectedWeaponModel selectedWeaponModel)
		{
		}

		public void Update()
		{
		}
	}
}

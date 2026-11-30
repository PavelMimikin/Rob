using System.Collections.Generic;
using AK.Wwise;
using Core.Updater;
using Game.Battle.EntityModel.Player.Weapon;
using Game.Battle.Equipment.Weapon;
using Models.References.Weapon;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.SoundHandling
{
	public class CharacterSelectedWeaponSwitchSoundUpdater : IUpdater
	{
		private readonly SelectedItemModel _selectedItemModel;

		private readonly WeaponViewDescriptions _weaponViewDescriptions;

		private readonly GameObject _soundEmitter;

		private readonly List<SoundEventView> _characterSoundEventViews;

		private WeaponDescription _oldSelectedWeapon;

		private Switch _weaponSwitch;

		public CharacterSelectedWeaponSwitchSoundUpdater(SelectedItemModel selectedItemModel, WeaponViewDescriptions weaponViewDescriptions, GameObject soundEmitter)
		{
		}

		public void Update()
		{
		}

		private void UpdateWeaponSwitch()
		{
		}

		private WeaponDescription GetSelectedWeapon()
		{
			return null;
		}
	}
}

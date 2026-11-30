using AK.Wwise;
using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Shoot;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.WeaponModel;
using Models.References.Weapon;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterShotSoundUpdater : IUpdater
	{
		private readonly CharacterFireModel _fireModel;

		private readonly IWeaponModel _weaponModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _startEvent;

		private readonly Event _stopEvent;

		private WeaponDescription _weaponDescription;

		private bool _isFiring;

		public CharacterShotSoundUpdater(CharacterFireModel fireModel, IWeaponModel weaponModel, GameObject soundEmitter, BattleCharacterViewDescription battleCharacterViewDescription)
		{
		}

		public void Update()
		{
		}

		private void StartFiring()
		{
		}

		private void StopFiring()
		{
		}
	}
}

using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Reloading;
using Game.Battle.Equipment.Weapon;
using Models.Models.WeaponReload;
using Models.References.Weapon;
using UnityEngine;

namespace Game.Battle.Entities.Player.Reload
{
	public class PlayerBackgroundReloadSoundUpdater : IUpdater
	{
		private readonly CharacterReloadingModel _reloading;

		private readonly WeaponViewDescriptions _weaponViewDescriptions;

		private readonly GameObject _soundEmitter;

		private readonly WeaponReloadModel _reloadModel;

		private bool _isReloading;

		private WeaponDescription _lastWeapon;

		private long _endTs;

		public PlayerBackgroundReloadSoundUpdater(CharacterReloadingModel reloading, WeaponReloadModel reloadModel, WeaponViewDescriptions weaponViewDescriptions, GameObject soundEmitter)
		{
		}

		public void Update()
		{
		}
	}
}

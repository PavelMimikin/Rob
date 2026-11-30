using AK.Wwise;
using ClientCore.Time;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.Player;
using Game.Battle.Inputs;
using Models.Models.EquipAmmoModel;
using Models.Models.Fire;
using Models.Models.SelectedQuickSlot;
using Models.Models.WeaponModel;
using Models.References.Weapon;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Shoot
{
	public class PlayerShotSoundUpdater : IUpdater
	{
		private readonly CharacterFireModel _fireModel;

		private readonly IWeaponModel _weaponModel;

		private readonly IEquipAmmoModel _equipAmmoModel;

		private readonly SelectedQuickSlotModel _selectedQuickSlotModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _startEvent;

		private readonly Event _stopImmediatelyEvent;

		private readonly Event _stopEvent;

		private readonly TimeModel _timeModel;

		private readonly FireModel _serverFireModel;

		private readonly PlayerClientModel _playerClientModel;

		private readonly ShotIntentionModel _shotIntentionModel;

		private readonly ShotParamsModel _automaticShotParamsModel;

		private readonly ShotParamsModel _singleShotParamsModel;

		private WeaponDescription _weaponDescription;

		private bool _isFiring;

		public PlayerShotSoundUpdater(CharacterFireModel fireModel, IWeaponModel weaponModel, IEquipAmmoModel equipAmmoModel, SelectedQuickSlotModel selectedQuickSlotModel, GameObject soundEmitter, BattleCharacterViewDescription battleCharacterViewDescription, TimeModel timeModel, FireModel serverFireModel, BattleModel battleModel, PlayerClientModel playerClientModel)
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

		private void StopFiringImmediately()
		{
		}

		private bool ShotParamsIsSet()
		{
			return false;
		}
	}
}

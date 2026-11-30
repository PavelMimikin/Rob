using ClientCore.Time;
using Core.Updater;
using Models.Models.BattleCharacter;
using Models.References.Weapon;

namespace Game.Battle.Inputs
{
	public class ShotIntentionUpdater : IStoppedUpdater
	{
		private readonly IBattleEntitiesModel _battleEntities;

		private readonly TimeModel _timeModel;

		private readonly InputModel _shotInput;

		private readonly ShotIntentionModel _shotIntentionModel;

		private readonly ShotInputLockModel _shotInputLockModel;

		private readonly InputIntentionModel _sprintIntentionModel;

		private bool _isShotInputTriggered;

		private bool _isShooting;

		private bool _isManualShotBlocked;

		private WeaponDescription _weaponDescription;

		public ShotIntentionUpdater(BattleModel battle)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}

		private void UpdateShotLockModel(bool isShotInputTriggered, WeaponDescription weapon)
		{
		}

		private bool CanShoot(WeaponDescription weapon, BattleCharacterModel serverModel)
		{
			return false;
		}

		private void StartFire(WeaponDescription weapon)
		{
		}

		private void ContinueFire(WeaponDescription weapon, BattleCharacterModel serverModel)
		{
		}

		private void StopFire()
		{
		}
	}
}

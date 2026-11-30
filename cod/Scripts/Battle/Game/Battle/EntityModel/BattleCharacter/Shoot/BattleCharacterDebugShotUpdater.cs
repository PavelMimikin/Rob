using ClientCore.Time;
using Core.Updater;
using Models.Models.Fire;
using Models.Models.ShotArgs;
using Models.Models.WeaponModel;

namespace Game.Battle.EntityModel.BattleCharacter.Shoot
{
	public class BattleCharacterDebugShotUpdater : IUpdater
	{
		private readonly TimeModel _time;

		private readonly IWeaponModel _weaponModel;

		private readonly ShotArgsModel _shotArgsModel;

		private readonly FireModel _fireModel;

		private long _lastShotTickIndex;

		public BattleCharacterDebugShotUpdater(TimeModel time, IWeaponModel weaponModel, ShotArgsModel shotArgsModel, FireModel fireModel)
		{
		}

		public void Update()
		{
		}
	}
}

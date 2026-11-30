using Core.Updater;
using Framework.Core.Now;
using Models.Models.WeaponReload;

namespace Game.Battle.EntityModel.BattleCharacter.Reloading
{
	public class CharacterReloadingProgressModelUpdater : IUpdater
	{
		private readonly WeaponReloadModel _weaponReload;

		private readonly CharacterReloadingModel _reloadingModel;

		private readonly INow _now;

		private long _endTs;

		private bool _isPrecast;

		public CharacterReloadingProgressModelUpdater(WeaponReloadModel weaponReload, CharacterReloadingModel reloadingModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}

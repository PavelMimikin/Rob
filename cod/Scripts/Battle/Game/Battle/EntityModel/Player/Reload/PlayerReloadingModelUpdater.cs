using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Reloading;
using Models.Models.BattleCharacterStateModel;
using Models.Models.ReloadParams;
using Models.Models.WeaponReload;

namespace Game.Battle.EntityModel.Player.Reload
{
	public class PlayerReloadingModelUpdater : IUpdater
	{
		private readonly WeaponReloadModel _weaponReload;

		private readonly ReloadParamsModel _reloadParamsModel;

		private readonly CharacterReloadingModel _reloadingModel;

		private readonly IBattleCharacterStateModel _stateModel;

		public PlayerReloadingModelUpdater(WeaponReloadModel weaponReload, ReloadParamsModel reloadParamsModel, CharacterReloadingModel reloadingModel, IBattleCharacterStateModel stateModel)
		{
		}

		public void Update()
		{
		}
	}
}

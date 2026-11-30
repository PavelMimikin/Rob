using Core.Updater;
using Models.Models.BattleCharacterStateModel;
using Models.Models.PrimitiveModel;
using Models.Models.WeaponModel;
using Models.Models.WeaponReload;

namespace Game.Battle.EntityModel.BattleCharacter.Reloading
{
	public class CharacterReloadingModelUpdater : IUpdater
	{
		private readonly WeaponReloadModel _weaponReload;

		private readonly CharacterReloadingModel _reloadingModel;

		private readonly IWeaponModel _weaponModel;

		private readonly IPrimitiveModel<bool> _isBackgroundReload;

		private readonly IBattleCharacterStateModel _stateModel;

		public CharacterReloadingModelUpdater(WeaponReloadModel weaponReload, CharacterReloadingModel reloadingModel, IWeaponModel weaponModel, IPrimitiveModel<bool> isBackgroundReload, IBattleCharacterStateModel stateModel)
		{
		}

		public void Update()
		{
		}
	}
}

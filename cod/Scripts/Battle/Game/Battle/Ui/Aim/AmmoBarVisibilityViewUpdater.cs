using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.BattleCharacter.Reloading;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using Game.Battle.Equipment.Weapon;

namespace Game.Battle.Ui.Aim
{
	public class AmmoBarVisibilityViewUpdater : IUpdater
	{
		private readonly CharacterReloadingModel _reloadingModel;

		private readonly CharacterArmedModel _characterArmedModel;

		private readonly INow _now;

		private readonly AmmoBarView _view;

		private readonly WeaponViewDescriptions _weaponViewDescriptions;

		private float _alpha;

		private long _tsToEndReload;

		public AmmoBarVisibilityViewUpdater(CharacterReloadingModel reloadingModel, CharacterArmedModel characterArmedModel, INow now, AmmoBarView view, WeaponViewDescriptions weaponViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private void SetAlpha(float alpha)
		{
		}
	}
}

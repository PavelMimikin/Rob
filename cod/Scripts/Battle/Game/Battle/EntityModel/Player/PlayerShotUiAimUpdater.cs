using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Shoot;
using Game.Battle.Ui;
using Game.Global.Settings;
using Models.Models.WeaponSpreadArgs;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerShotUiAimUpdater : IUpdater
	{
		private readonly CharacterFireModel _fireModel;

		private readonly AimPointerView _view;

		private readonly WeaponSpreadArgsModel _spreadArgsModel;

		private readonly InBattleSettingsModel _inBattleSettingsModel;

		public PlayerShotUiAimUpdater(CharacterFireModel fireModel, AimPointerView view, WeaponSpreadArgsModel spreadArgsModel, InBattleSettingsModel inBattleSettingsModel)
		{
		}

		public void Update()
		{
		}
	}
}

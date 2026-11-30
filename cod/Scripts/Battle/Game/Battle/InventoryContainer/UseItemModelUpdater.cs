using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Inventory;
using Game.Global;
using Game.Global.Settings;
using Game.Shared.Models;
using Models.Models.BattleCharacter;
using Models.Prediction.BattleInput;

namespace Game.Battle.InventoryContainer
{
	public class UseItemModelUpdater : UpdaterPoolItem, IUpdater
	{
		private UseItemModel _useItemModel;

		private BattleInputModel _battleInputModel;

		private BattleCharacterModel _battleCharacterModel;

		private PersonalNotificationModel _personalNotificationModel;

		private UnavailableTargetActionsKeys _unavailableTargetActionsKeys;

		private InBattleSettingsModel _inBattleSettingsModel;

		public UseItemModelUpdater Init(GlobalModel globalModel, UseItemModel useItemModel, BattleInputModel battleInputModel, BattleCharacterModel battleCharacterModel, UnavailableTargetActionsKeys unavailableTargetActionsKeys)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void ItemUse(IItemMoveContext from)
		{
		}

		private void WeaponReloading(IItemMoveContext from, IItemMoveContext to)
		{
		}

		private void InventoryItemInput(IItemMoveContext from, IItemMoveContext to)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}

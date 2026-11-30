using Core.Updater;
using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Global;
using Game.Global.Settings;
using Game.Shared.Models;
using Models.Models.BattleCharacter;
using Models.Models.SelectedQuickSlot;
using Models.Prediction.BattleInput;
using Models.References.Inventory;

namespace Game.Battle.Inputs
{
	public class UseItemInputUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly IBattleEntitiesModel _battleEntities;

		private readonly InputModel _useItemModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly PersonalNotificationModel _personalNotification;

		private readonly UsableItemNotificationKeys _usableItemNotificationKeys;

		private readonly NotificationKeys _notificationKeys;

		private readonly InBattleSettingsModel _inBattleSettingsModel;

		private readonly ISetNow _now;

		private bool _isTriggered;

		public UseItemInputUpdater(BattleModel battle, GlobalModel globalModel, BattleScreenContent content)
		{
		}

		public void Update()
		{
		}

		private void UpdateWeapon(BattleCharacterModel playerModel)
		{
		}

		private void UpdatePocket(BattleCharacterModel playerModel, bool isTriggered, bool isPressEvent, SelectedQuickSlotModel quickSlot)
		{
		}

		private void HandleUsableItemInput(UsableItemDescription item, BattleCharacterModel playerModel)
		{
		}

		private void TryUseFromInventory(BattleCharacterModel playerModel)
		{
		}

		private void HandleThrowableItemHoldInput(BattleCharacterModel playerModel)
		{
		}

		private void TryThrowFromInventory(BattleCharacterModel playerModel)
		{
		}

		private void HandleThrowableItemReleaseInput(BattleCharacterModel playerModel)
		{
		}
	}
}

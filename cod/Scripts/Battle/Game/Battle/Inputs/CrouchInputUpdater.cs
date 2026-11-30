using Core.Updater;
using Game.Battle.Inventory;
using Game.Shared.Models;
using Models.Models.CrouchSitDown;
using Models.Models.CrouchStandUp;
using Models.Prediction.BattleInput;

namespace Game.Battle.Inputs
{
	public class CrouchInputUpdater : IUpdater
	{
		private readonly InputModel _crouchInputModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly InputIntentionModel _sprintIntentionModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PersonalNotificationModel _notificationModel;

		private readonly LocalizationKeys _localizationKeys;

		private readonly CrouchStandUpModel _crouchStandUpModel;

		private readonly CrouchSitDownModel _crouchSitDownModel;

		private readonly InventoryDialogModel _inventoryDialogModel;

		public CrouchInputUpdater(BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, PersonalNotificationModel notificationModel, LocalizationKeys localizationKeys, CrouchStandUpModel crouchStandUpModel, CrouchSitDownModel crouchSitDownModel)
		{
		}

		public void Update()
		{
		}

		private bool IsDisableCrouch()
		{
			return false;
		}
	}
}

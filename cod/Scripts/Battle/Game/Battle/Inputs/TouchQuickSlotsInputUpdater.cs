using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using Models.References.Inventory;

namespace Game.Battle.Inputs
{
	public class TouchQuickSlotsInputUpdater : IUpdater
	{
		private readonly QuickSlotsInputModel _quickSlotsInputModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private QuickSlotDescription _triggeredSlot;

		public TouchQuickSlotsInputUpdater(QuickSlotsInputModel quickSlotsInputModel, BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel, PersonalNotificationModel personalNotificationModel, LocalizationKeys localizationKeys)
		{
		}

		public void Update()
		{
		}

		private QuickSlotDescription GetTriggeredSlot()
		{
			return null;
		}

		private void ClearInput()
		{
		}
	}
}

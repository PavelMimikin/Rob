using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Shared.Models;
using Models.Models.BattleCharacter;
using Models.Models.QuickSlots;
using Models.Prediction.BattleInput;
using Models.References.Inventory;

namespace Game.Battle.Inputs
{
	public class KeyboardQuickSlotsInputUpdater : IUpdater
	{
		private readonly QuickSlotsInputModel _quickSlotsInputModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly BattleInputModel _battleInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private QuickSlotDescription _triggeredSlot;

		public KeyboardQuickSlotsInputUpdater(QuickSlotsInputModel quickSlotsInputModel, BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel, PersonalNotificationModel personalNotificationModel, LocalizationKeys localizationKeys)
		{
		}

		public void Update()
		{
		}

		private void UpdateToggleSelectedSlotInput()
		{
		}

		private void UpdateSelectSlotInput()
		{
		}

		private bool LockQuickSlotsInHoldingCell(BattleCharacterModel model)
		{
			return false;
		}

		private QuickSlotDescription GetTriggeredSlot()
		{
			return null;
		}

		private QuickSlotDescription FindSuitableSlot(QuickSlotsModel quickSlots)
		{
			return null;
		}

		private void ClearInput()
		{
		}
	}
}

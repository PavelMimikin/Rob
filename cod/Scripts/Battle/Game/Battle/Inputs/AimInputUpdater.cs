using Core.Updater;
using Game.Battle.Inventory;
using Models.Models.BattleCharacter;
using Models.Prediction.BattleInput;

namespace Game.Battle.Inputs
{
	public class AimInputUpdater : IUpdater
	{
		private readonly InputModel _aimInputModel;

		private readonly InputModel _jumpInputModel;

		private readonly AutoAimIntentionModel _autoAimIntentionModel;

		private readonly InputIntentionModel _sprintIntentionModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly InventoryDialogModel _inventoryDialogModel;

		private bool _wasInProlongedInteraction;

		private bool _isHoldConsumedByProlongedInteraction;

		public AimInputUpdater(InputModel aimInputModel, InputModel jumpInputModel, AutoAimIntentionModel autoAimIntentionModel, InputIntentionModel sprintIntentionModel, IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel, InventoryDialogModel inventoryDialogModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateHoldConsumedByProlongedInteraction(bool isInProlongedInteraction)
		{
		}

		private void UpdateAimHoldMode(bool serverTargetAiming)
		{
		}

		private void UpdateAimPressMode(bool serverTargetAiming)
		{
		}

		private void InterruptAim(BattleCharacterModel serverModel)
		{
		}

		private void UpdateSprintIntention(bool serverTargetAiming, bool hasWeapon)
		{
		}
	}
}

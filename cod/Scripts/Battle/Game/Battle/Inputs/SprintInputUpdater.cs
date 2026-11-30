using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.Player;
using Game.Shared.Models;
using Models.Models.BattleCharacter;
using Models.Models.Crouch;
using Models.Models.Intention;
using Models.Models.ItemActionProcess;
using Models.Models.Surrender;
using Models.Models.WeaponReload;
using Models.Prediction.BattleInput;

namespace Game.Battle.Inputs
{
	public class SprintInputUpdater : IUpdater
	{
		private readonly InputModel _sprintInputModel;

		private readonly InputIntentionModel _sprintIntentionModel;

		private readonly ShotInputLockModel _shotInputLockModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly PlayerMovementInputModel _moveModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private bool _wasSprintTriggered;

		private bool _wasShotSprintTargetState;

		private bool _isSprintIntentionLocked;

		private bool _wasEmotionActive;

		public SprintInputUpdater(InputModel sprintInputModel, InputIntentionModel sprintIntentionModel, ShotInputLockModel shotInputLockModel, IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel, PlayerMovementInputModel moveModel, PersonalNotificationModel personalNotificationModel, UnavailableTargetActionsKeys unavailableKeys)
		{
		}

		public void Update()
		{
		}

		private void NotifySprintWithCargo(bool wasIntention, bool hasIntention, BattleCharacterModel server)
		{
		}

		private bool CanSprint()
		{
			return false;
		}

		private void UpdateSprintIntentionLock(bool isEmotionActive, bool isSprintTargetState)
		{
		}

		private bool IsSprintCancelRequested()
		{
			return false;
		}

		private void UpdateSprintData(bool isSprintTriggered, bool isSprintTargetState)
		{
		}

		private void UpdateSprintInput(BattleCharacterModel server, bool isSprintTargetState, bool isEmotionActive)
		{
		}

		private void UpdateShotLock(bool isShotSprintTargetState)
		{
		}

		private bool IsSprintTargetStateCheckDirection(bool isSprintTriggered, bool isSprintInterrupt)
		{
			return false;
		}

		private bool IsTargetStatePressMode(bool isSprintTriggered, bool isSprintInterruptActive)
		{
			return false;
		}

		private bool IsTargetStateHoldMode(bool isSprintTriggered, bool isSprintInterruptActive)
		{
			return false;
		}

		private bool IsSprintInterrupt(WeaponReloadModel weaponReload, IntentionModel reloadIntention, SurrenderModel surrenderModel, ItemActionProcessModel itemActionProcess, CrouchModel crouch)
		{
			return false;
		}
	}
}

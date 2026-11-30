using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Shared.Models;
using Models.Prediction.BattleInput;

namespace Game.Battle.Inputs
{
	public class MeleeAttackInputUpdater : IUpdater
	{
		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly LocalizationKeys _localizationKeys;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly IBattleEntitiesModel _battleEntities;

		private readonly BattleInputModel _battleInputModel;

		private readonly InputModel _meleeAttackInput;

		private readonly InputModel _shotInputModel;

		private readonly InputIntentionModel _sprintIntentionModel;

		private readonly InputModel _sprintInputModel;

		private readonly ShotInputLockModel _shotInputLockModel;

		public MeleeAttackInputUpdater(BattleModel battleModel, PersonalNotificationModel personalNotificationModel, LocalizationKeys localizationKeys)
		{
		}

		public void Update()
		{
		}
	}
}

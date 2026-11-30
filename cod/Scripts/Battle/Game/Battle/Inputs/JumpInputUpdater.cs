using ClientCore.Time;
using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Shared.Models;
using Models.Prediction.BattleInput;

namespace Game.Battle.Inputs
{
	public class JumpInputUpdater : IUpdater
	{
		private const long _jumpIntentionBufferDelay = 250L;

		private readonly InputModel _jumpInputModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly TimeModel _timeModel;

		private long? _jumpBufferTs;

		public JumpInputUpdater(InputModel jumpInputModel, BattleInputModel battleInputModel, UnavailableTargetActionsKeys unavailableKeys, IBattleEntitiesModel battleEntitiesModel, PersonalNotificationModel personalNotificationModel, TimeModel timeModel)
		{
		}

		public void Update()
		{
		}
	}
}

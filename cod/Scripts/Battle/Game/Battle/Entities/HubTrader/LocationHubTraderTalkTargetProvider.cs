using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Entities.Player.Talks;
using Game.Battle.EntityModel.CharacterLaunderer;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Tutorial;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Entities.HubTrader
{
	public class LocationHubTraderTalkTargetProvider : TargetActionsProvider
	{
		private readonly TutorialModel _tutorialModel;

		private readonly BattleModel _battleModel;

		private readonly DefaultTalkTargetActions _actions;

		private readonly TalkViewDescriptions _talkViewDescriptions;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly TalkDescription _talk;

		private readonly LocalizedString _talkInappropriateRoleNotify;

		public LocationHubTraderTalkTargetProvider(GlobalModel globalModel, BattleModel battleModel, DefaultTalkTargetActions actions, BattleScreenContent content, TalkDescription talk, LocalizedString targetLennyName)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}

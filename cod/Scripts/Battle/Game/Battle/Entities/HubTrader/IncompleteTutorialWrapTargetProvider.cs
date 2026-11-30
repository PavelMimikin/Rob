using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Global.Tutorial;
using Game.Targets;

namespace Game.Battle.Entities.HubTrader
{
	public class IncompleteTutorialWrapTargetProvider : TargetActionsProvider
	{
		private readonly TargetActionsProvider _targetActionsProvider;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly TutorialModel _tutorialModel;

		private readonly TargetAction _targetAction;

		public IncompleteTutorialWrapTargetProvider(TargetActionsProvider targetActionsProvider, UnavailableTargetActionsKeys unavailableKeys, TutorialModel tutorialModel, TargetAction targetAction)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}

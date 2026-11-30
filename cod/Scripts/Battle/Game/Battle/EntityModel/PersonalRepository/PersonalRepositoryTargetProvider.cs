using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Global.Tutorial;
using Game.Targets;

namespace Game.Battle.EntityModel.PersonalRepository
{
	public class PersonalRepositoryTargetProvider : TargetActionsProvider
	{
		private readonly BattleModel _battleModel;

		private readonly TutorialModel _tutorialModel;

		private readonly PersonalRepositoryTargetActions _actions;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		public PersonalRepositoryTargetProvider(BattleModel battleModel, TutorialModel tutorialModel, PersonalRepositoryTargetActions actions, BattleScreenContent battleScreenContent)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}

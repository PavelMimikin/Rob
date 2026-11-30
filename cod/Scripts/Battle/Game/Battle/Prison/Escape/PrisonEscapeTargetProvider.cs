using System.Collections.Generic;
using Game.Battle.Target;
using Game.Global.Tutorial;
using Game.Targets;

namespace Game.Battle.Prison.Escape
{
	public class PrisonEscapeTargetProvider : TargetActionsProvider
	{
		private readonly PrisonEscapeTargetActions _targetActions;

		private readonly TutorialModel _tutorialModel;

		private readonly LocalizationKeys _localizationKeys;

		public PrisonEscapeTargetProvider(PrisonEscapeTargetActions targetActions, TutorialModel tutorialModel, LocalizationKeys localizationKeys)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}

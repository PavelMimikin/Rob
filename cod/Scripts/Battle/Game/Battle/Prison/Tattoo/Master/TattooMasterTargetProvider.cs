using System.Collections.Generic;
using Game.Battle.Target;
using Game.Global.Tutorial;
using Game.Targets;

namespace Game.Battle.Prison.Tattoo.Master
{
	public class TattooMasterTargetProvider : TargetActionsProvider
	{
		private readonly TattooMasterTargetActions _targetActions;

		private readonly TutorialModel _tutorialModel;

		private readonly LocalizationKeys _localizationKeys;

		public TattooMasterTargetProvider(TattooMasterTargetActions targetActions, TutorialModel tutorialModel, LocalizationKeys localizationKeys)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}

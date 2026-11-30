using Core.Updater;
using Game.Battle.Entities.Player.Talks;
using Game.Global.Reputation;
using Game.Global.Tattoo.Dialog;
using Game.Global.Tutorial;
using Game.Shared.Models.Screens;
using Models.References.Location;

namespace Game.Battle.Tutorial
{
	public class PrisonTattooResetTutorialUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly TalkDialogModel _talkDialogModel;

		private readonly ComputedLocationDescription _computedLocationDescription;

		private readonly ReputationDialogModel _reputationDialogModel;

		private readonly TattooUnlockDialogModel _tattooUnlockDialogModel;

		private readonly ScreenVisibilityTracker _awardDialogTracker;

		public PrisonTattooResetTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, ReputationDialogModel reputationDialogModel, TattooUnlockDialogModel tattooUnlockDialogModel)
		{
		}

		public void Update()
		{
		}

		private bool IsTattooMasterTalk()
		{
			return false;
		}

		private void ResetStep()
		{
		}
	}
}

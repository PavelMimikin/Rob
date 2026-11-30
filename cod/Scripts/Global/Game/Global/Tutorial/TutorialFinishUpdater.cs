using Core.Updater;

namespace Game.Global.Tutorial
{
	public class TutorialFinishUpdater : IUpdater
	{
		private readonly TutorialFinishDialogModel _finishDialogModel;

		private readonly TutorialModel _tutorialModel;

		private bool _isTutorialActive;

		public TutorialFinishUpdater(TutorialFinishDialogModel finishDialogModel, TutorialModel tutorialModel)
		{
		}

		public void Update()
		{
		}
	}
}

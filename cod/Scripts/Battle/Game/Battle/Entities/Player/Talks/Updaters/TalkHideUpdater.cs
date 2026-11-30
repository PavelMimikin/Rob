using Core.Updater;

namespace Game.Battle.Entities.Player.Talks.Updaters
{
	public class TalkHideUpdater : IUpdater
	{
		private readonly TalkDialogModel _talkDialogModel;

		private readonly TalkInternalModel _talkInternalModel;

		private readonly TalkDialogView _view;

		private bool _isHidden;

		internal TalkHideUpdater(TalkDialogModel talkDialogModel, TalkInternalModel talkInternalModel, TalkDialogView view)
		{
		}

		public void Update()
		{
		}
	}
}

using Core.Updater;

namespace Game.Battle.Entities.Player.Talks.Updaters
{
	internal class TalkGraphViewUpdater : IUpdater
	{
		private readonly TalkInternalModel _model;

		private readonly IUpdater _updater;

		public TalkGraphViewUpdater(TalkInternalModel model, BattleScreenContent battleScreenContent, TalkDialogView view)
		{
		}

		public void Update()
		{
		}
	}
}

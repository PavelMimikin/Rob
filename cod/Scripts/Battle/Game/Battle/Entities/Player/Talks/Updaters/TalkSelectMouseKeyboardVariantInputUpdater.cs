using Core.Updater;

namespace Game.Battle.Entities.Player.Talks.Updaters
{
	internal class TalkSelectMouseKeyboardVariantInputUpdater : IUpdater
	{
		private readonly TalkInternalModel _model;

		private readonly TalkDialogView _view;

		private readonly InputActions.BattleActions _inputActions;

		public TalkSelectMouseKeyboardVariantInputUpdater(TalkInternalModel model, TalkDialogView view, InputActions.BattleActions inputActions)
		{
		}

		public void Update()
		{
		}
	}
}

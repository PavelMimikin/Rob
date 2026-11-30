using Core.Updater;
using Game.Battle.Inputs;

namespace Game.Battle.Entities.Player.Talks.Updaters
{
	internal class TalkUseVariantInputUpdater : IUpdater
	{
		private readonly TalkInternalModel _model;

		private readonly TalkDialogModel _dialogModel;

		private readonly TalkDialogView _view;

		private readonly InputModel _useInputModel;

		private readonly InputModel _backInputModel;

		public TalkUseVariantInputUpdater(TalkInternalModel model, TalkDialogModel dialogModel, TalkDialogView view, InputModel useInputModel, InputModel backInputModel)
		{
		}

		public void Update()
		{
		}
	}
}

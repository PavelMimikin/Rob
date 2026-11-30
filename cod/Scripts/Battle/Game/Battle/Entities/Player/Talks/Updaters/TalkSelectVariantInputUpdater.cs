using Core.Updater;
using Game.Battle.Inputs;
using UI;

namespace Game.Battle.Entities.Player.Talks.Updaters
{
	internal class TalkSelectVariantInputUpdater : IUpdater
	{
		private readonly InputModel _inputModel;

		private readonly PointerButtonView _button;

		private readonly TalkInternalModel _model;

		private readonly TalkDialogModel _dialogModel;

		private readonly int _buttonIndex;

		private readonly PointerTriggerMode _triggerMode;

		private bool _isTriggered;

		public TalkSelectVariantInputUpdater(InputModel inputModel, PointerButtonView button, TalkInternalModel model, TalkDialogModel dialogModel, int buttonIndex, PointerTriggerMode triggerMode)
		{
		}

		public void Update()
		{
		}

		private bool ConsumeClicked(PointerButtonView button)
		{
			return false;
		}
	}
}

using Core.Updater;
using UI;

namespace Game.Battle.Inputs
{
	public class MultiButtonTouchInputUpdater : IUpdater
	{
		private readonly InputModel _inputModel;

		private readonly PointerTriggerMode _triggerMode;

		private readonly PointerButtonView[] _buttonViews;

		public MultiButtonTouchInputUpdater(InputModel inputModel, PointerTriggerMode triggerMode, params PointerButtonView[] buttonViews)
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

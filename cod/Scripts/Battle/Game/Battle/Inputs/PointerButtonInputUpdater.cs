using Core.Updater;
using UI;

namespace Game.Battle.Inputs
{
	public class PointerButtonInputUpdater : IUpdater
	{
		private readonly InputModel _inputModel;

		private readonly PointerButtonView _button;

		private readonly PointerTriggerMode _triggerMode;

		public PointerButtonInputUpdater(InputModel inputModel, PointerButtonView button, PointerTriggerMode triggerMode = PointerTriggerMode.TouchOnce)
		{
		}

		public void Update()
		{
		}

		private bool ConsumeClicked()
		{
			return false;
		}
	}
}

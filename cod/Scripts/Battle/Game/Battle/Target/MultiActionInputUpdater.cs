using Core.Updater;
using Game.Battle.Inputs;
using Game.Targets;
using UI;

namespace Game.Battle.Target
{
	public class MultiActionInputUpdater : IUpdater
	{
		private readonly InputModel _inputModel;

		private readonly PointerButtonView _button;

		private readonly TargetModel _targetModel;

		private readonly int _pointerButtonViewIndex;

		private readonly PointerTriggerMode _triggerMode;

		private bool _isTriggered;

		public MultiActionInputUpdater(InputModel inputModel, PointerButtonView button, TargetModel targetModel, int pointerButtonViewIndex, PointerTriggerMode triggerMode = PointerTriggerMode.TouchOnce)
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

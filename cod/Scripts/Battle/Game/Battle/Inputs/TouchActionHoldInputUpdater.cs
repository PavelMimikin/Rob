using Core.Updater;
using UI;

namespace Game.Battle.Inputs
{
	public class TouchActionHoldInputUpdater : IUpdater
	{
		private readonly InputHoldModel _inputModel;

		private readonly HoldPointerButtonView _pointerButtonView;

		private bool _isTouch;

		public TouchActionHoldInputUpdater(InputHoldModel inputModel, HoldPointerButtonView pointerButtonView)
		{
		}

		public void Update()
		{
		}
	}
}

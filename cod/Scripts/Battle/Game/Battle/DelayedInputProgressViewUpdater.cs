using Core.Updater;
using Game.Global.UI;

namespace Game.Battle
{
	public class DelayedInputProgressViewUpdater : IUpdater
	{
		private readonly DelayedInputActionModel _delayedInputActionModel;

		private readonly GlobalInputHoldModel _globalInputHold;

		private bool _hasProgress;

		public DelayedInputProgressViewUpdater(DelayedInputActionModel delayedInputActionModel, GlobalInputHoldModel globalInputHold)
		{
		}

		public void Update()
		{
		}
	}
}

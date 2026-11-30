using System;
using Game.Battle.Inputs;

namespace Game.Battle
{
	public class DelayedInputActionModel
	{
		private readonly InputModel _inputModel;

		private float _startTs;

		private Action _action;

		private float _endTs;

		public DelayedInputActionModel(InputModel inputModel)
		{
		}

		public void Delay(Action action, float delay)
		{
		}

		public void Clear()
		{
		}

		public bool TryInvokeAction()
		{
			return false;
		}

		public bool TryGetProgress(out float progress)
		{
			progress = default(float);
			return false;
		}
	}
}

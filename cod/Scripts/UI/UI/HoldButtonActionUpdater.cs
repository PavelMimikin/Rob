using System;
using Core.Updater;

namespace UI
{
	public class HoldButtonActionUpdater : IUpdater
	{
		private readonly Action _holdAction;

		private readonly HoldPointerButtonView _holdPointerButton;

		public HoldButtonActionUpdater(Action holdAction, HoldPointerButtonView holdPointerButton)
		{
		}

		public void Update()
		{
		}
	}
}

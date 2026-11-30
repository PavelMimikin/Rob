using System;
using Core.Updater;
using UI;

namespace Game.Global.Checkbox
{
	public class CheckboxViewActionUpdater : IUpdater
	{
		private readonly Action<bool> _action;

		private readonly ToggleStateView _toggleView;

		public CheckboxViewActionUpdater(Action<bool> action, ToggleStateView toggleView)
		{
		}

		public void Update()
		{
		}
	}
}

using System;
using Core.Updater;

namespace UI
{
	public class DropdownChangeActionUpdater : IUpdater
	{
		private readonly Action<int> _action;

		private readonly DropdownView _dropdown;

		private int _selectedIndex;

		public DropdownChangeActionUpdater(Action<int> action, DropdownView dropdown)
		{
		}

		public void Update()
		{
		}
	}
}

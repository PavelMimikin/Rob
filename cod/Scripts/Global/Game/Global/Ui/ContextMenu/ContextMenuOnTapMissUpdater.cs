using System;
using Core.Updater;

namespace Game.Global.UI.ContextMenu
{
	public class ContextMenuOnTapMissUpdater : IUpdater
	{
		private readonly InputActions _inputActions;

		private readonly ContextMenuView _contextMenuView;

		private readonly Action _onTapMiss;

		public ContextMenuOnTapMissUpdater(InputActions inputActions, ContextMenuView contextMenuView, Action onTapMiss)
		{
		}

		public void Update()
		{
		}
	}
}

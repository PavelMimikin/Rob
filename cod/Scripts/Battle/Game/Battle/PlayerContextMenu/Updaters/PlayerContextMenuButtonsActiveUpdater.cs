using System;
using Core.Updater;
using Game.Battle.PlayerContextMenu.Enums;
using Game.Battle.PlayerContextMenu.View;

namespace Game.Battle.PlayerContextMenu.Updaters
{
	public class PlayerContextMenuButtonsActiveUpdater : IUpdater
	{
		private readonly PlayerContextMenuView _dialogView;

		private readonly Func<ContextMenuButtonType, bool> _getIsActive;

		public PlayerContextMenuButtonsActiveUpdater(PlayerContextMenuView dialogView, Func<ContextMenuButtonType, bool> getIsActive)
		{
		}

		public void Update()
		{
		}
	}
}

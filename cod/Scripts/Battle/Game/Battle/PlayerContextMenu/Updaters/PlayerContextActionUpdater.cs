using Core.Updater;
using Game.Battle.Emotion.Updaters;
using Game.Battle.PlayerContextMenu.InputHandlers;
using Game.Battle.PlayerContextMenu.View;

namespace Game.Battle.PlayerContextMenu.Updaters
{
	internal class PlayerContextActionUpdater : IUpdater
	{
		private readonly PlayerContextMenuView _playerContextMenuView;

		private readonly PlayerContextMenuActions _playerContextMenuActions;

		private readonly SectorInputModel _sectorInputModel;

		public PlayerContextActionUpdater(PlayerContextMenuView playerContextMenuView, PlayerContextMenuActions playerContextMenuActions, SectorInputModel sectorInputModel)
		{
		}

		public void Update()
		{
		}
	}
}

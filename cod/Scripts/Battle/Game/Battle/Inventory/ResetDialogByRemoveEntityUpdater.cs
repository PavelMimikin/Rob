using ClientCore.CharacterSlotsModel;
using Core.Updater;
using Game.Battle.PlayerContextMenu;

namespace Game.Battle.Inventory
{
	public class ResetDialogByRemoveEntityUpdater : IUpdater
	{
		private readonly PlayerContextMenuModel _menuModel;

		private readonly ClientCharacterSlotsModel _slotsModel;

		public ResetDialogByRemoveEntityUpdater(PlayerContextMenuModel menuModel, ClientCharacterSlotsModel slotsModel)
		{
		}

		public void Update()
		{
		}
	}
}

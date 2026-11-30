using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Laptop;
using Game.Common;
using Game.Global.ModalDialog;
using Game.Global.PlayerPrefsFile;

namespace Game.Battle.Inventory
{
	public class UnsetItemUpdater : IUpdater
	{
		private readonly ItemMoveModel _model;

		private readonly UnsetItemMoveModel _unsetItemMoveModel;

		private readonly LaptopDialogModel _laptopDialogModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly InventoryKeys _inventoryKeys;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly InputActions _inputActions;

		private readonly PlayerPrefsModel _playerPrefsModel;

		public UnsetItemUpdater(BattleModel battleModel, ModalDialogModel modalDialogModel, InventoryKeys inventoryKeys, GlobalScreenContent globalScreenContent, InputActions inputActions, PlayerPrefsModel playerPrefsModel)
		{
		}

		public void Update()
		{
		}

		private void OnUnset(IItemMoveContext from)
		{
		}
	}
}

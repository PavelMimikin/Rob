using Game.Battle.EntityModel.Player;
using Game.Common;
using Game.Global.ModalDialog;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public class ItemSplitSliderDialogRules
	{
		private readonly ModalDialogModel _modalDialogModel;

		private readonly InventoryModels _inventoryModels;

		private readonly ItemSplitModel _itemSplitModel;

		private readonly ItemMoveModel _itemMoveModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly InventorySelectedModel _inventorySelectedModel;

		private readonly PlayerEntityModel _playerEntityModel;

		public ItemSplitSliderDialogRules(ModalDialogModel modalDialogModel, InventoryModels inventoryModels, PlayerEntityModel playerEntityModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent)
		{
		}

		public void OpenInputSliderDialog(int minSliderValue, int maxSliderValue, int currentSliderValue, InventoryItemDescription itemDescription, InputActions inputActions)
		{
		}

		private void OnClosedModalDialog()
		{
		}

		private void Split(SliderInputFieldModel model)
		{
		}
	}
}

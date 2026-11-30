using Game.Battle.DirtyCash;
using Game.Battle.EntityModel.Player;
using Game.Battle.ShopSplit;
using Game.Common;
using Game.Global.Inventory;
using Game.Global.ModalDialog;

namespace Game.Battle.Inventory.ShopSplit
{
	public class TraderSplitSliderDialogRules
	{
		private readonly ModalDialogModel _modalDialogModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly ShopSplitModel _shopSplitModel;

		private readonly DirtyCashModel _laptopDirtyCashModel;

		private readonly InputActions _inputActions;

		private readonly PlayerEntityModel _playerEntityModel;

		private readonly InventoryItemViewDescriptions _itemViewDescriptions;

		public TraderSplitSliderDialogRules(ModalDialogModel modalDialogModel, PlayerEntityModel playerEntityModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ShopSplitModel shopSplitModel, DirtyCashModel laptopDirtyCashModel, InputActions inputActions)
		{
		}

		public void OpenSliderDialog(int minSliderValue, int maxSliderValue, int currentSliderValue)
		{
		}

		private void Buy(SliderInputFieldModel model)
		{
		}

		private bool BuyValidator()
		{
			return false;
		}
	}
}

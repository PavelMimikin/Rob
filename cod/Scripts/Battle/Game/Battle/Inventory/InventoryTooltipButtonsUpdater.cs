using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Equipment;
using Game.Battle.EntityModel.Player;
using Game.Battle.Map;
using Game.Battle.ShopSplit;
using Game.Battle.VendorTree.Models;
using Game.Global;
using Game.Global.UI.Tooltip;
using Game.Shared.Models;
using Game.Shared.Models.Screens;
using Models.Models.Realm;

namespace Game.Battle.Inventory
{
	public class InventoryTooltipButtonsUpdater : IUpdater
	{
		private readonly ItemSplitModel _itemSplitModel;

		private readonly ItemMoveModel _itemMoveModel;

		private readonly InventorySelectedModel _inventorySelectedModel;

		private readonly CurrentInventoryModel _currentInventoryModel;

		private readonly UseItemsRule _useItemsRule;

		private readonly ShopSplitModel _shopSplitModel;

		private readonly IUpdater _updater;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly BattleUISoundModel _uiSoundModel;

		private readonly IScreenModel _inventoryScreenModel;

		private readonly TooltipModel _tooltipModel;

		private readonly PlayerEntityModel _player;

		private readonly UnlockRequirementItemPositionModel _unlockRequirementItemPositionModel;

		private readonly LocalizationKeys _localizationKeys;

		private readonly UnsetItemMoveModel _unsetItemMoveModel;

		private readonly MapDialogModel _mapDialogModel;

		private readonly VendorTreeDialogModel _vendorTreeDialogModel;

		private readonly InventoryModels _inventoryModels;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly RealmVersion _realmVersion;

		public InventoryTooltipButtonsUpdater(BattleModel battleModel, GlobalModel globalModel, InventoryModels inventoryModels, CurrentInventoryModel currentInventoryModel, ItemTooltipView tooltipView, BattleScreenContent battleScreenContent, IScreenModel inventoryScreenModel, PlayerEntityModel player)
		{
		}

		private void OnMoveButtonClicked()
		{
		}

		private void OnFindMapClicked()
		{
		}

		public void Update()
		{
		}

		private void OnUseButtonClicked()
		{
		}

		private void OnEquipUnequipButtonClicked()
		{
		}

		private void OnSplitButtonClicked()
		{
		}

		private void OnDropButtonClicked()
		{
		}

		private void OnSellButtonClicked()
		{
		}

		private void OnBuyButtonClicked()
		{
		}

		private void OnUnloadButtonClicked()
		{
		}

		private void OnReloadButtonClicked()
		{
		}

		private void OnFindInVendorClicked()
		{
		}

		private void OnUseConsumableItemClicked()
		{
		}
	}
}

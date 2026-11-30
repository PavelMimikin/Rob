using Core.Updater;
using Game.Battle.VendorTree.Models;
using Game.Battle.VendorTree.Views;
using Game.Common;
using Game.Global.Inventory;
using Game.Global.UI;
using Game.Global.UI.Tooltip;
using Models.Models.BattleCharacter;
using Models.Models.Coins;
using Models.Models.RegionUserSettlement;
using Models.Models.UnlockedVendorTreeNodes;
using Models.References;
using Models.References.VendorTree;
using UI;
using UI.NumberSuffix;
using UnityEngine.Localization.Components;

namespace Game.Battle.VendorTree
{
	public class VendorTreeRequirementsViewUpdater : IUpdater
	{
		private readonly VendorTreeDialogModel _model;

		private readonly RegionUserSettlementModel _settlementModel;

		private readonly BattleModeDescription _battleMode;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleCharacterModel _battleCharacterModel;

		private readonly CoinsModel _coinsModel;

		private readonly CoinsAccessModel _coinsAccessModel;

		private readonly UnlockedVendorTreeNodesModel _unlockedVendorTreeNodes;

		private readonly PointerButtonsItemModel _itemsForTooltipModel;

		private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		private readonly NumberSuffixViewDescriptions _numberSuffixViewDescriptions;

		private readonly Text _unlockLocalize;

		private readonly Text<Money, string> _unlockWithPriceLocalize;

		private readonly VendorTreeRequirementsView _view;

		private readonly CompositeButtonView _buttonView;

		private readonly LocalizeStringEvent _buttonLocalize;

		private readonly string _enoughMoneyColor;

		private readonly string _notEnoughMoneyColor;

		private readonly string _enoughMoneyColorOnInactive;

		private VendorTreeNodeDescription _selectedNode;

		private VendorTreeNodeParams _selectedNodeParams;

		private bool _isUnlocked;

		private bool _isLockedByImprisonmentYears;

		private bool _isLoadingItems;

		public VendorTreeRequirementsViewUpdater(VendorTreeDialogModel model, RegionUserSettlementModel settlementModel, BattleModeDescription battleMode, BattleModel battleModel, PointerButtonsItemModel itemsForTooltipModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, VendorTreeTooltipView infoPanelView)
		{
		}

		public void Update()
		{
		}

		private void RedrawBankAccountCondition()
		{
		}

		private void RedrawTierCondition()
		{
		}

		private void RedrawRequirementNodesCondition()
		{
		}

		private void RedrawItemsCondition()
		{
		}

		private void UpdateItemsCount()
		{
		}

		private void RedrawUnlockButtonView()
		{
		}
	}
}

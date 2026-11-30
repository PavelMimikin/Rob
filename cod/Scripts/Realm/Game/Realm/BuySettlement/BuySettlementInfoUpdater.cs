using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Inventory;
using Game.Global.UI;
using Models.Models.Realm;
using Models.References;
using Models.References.Realm;

namespace Game.Realm.BuySettlement
{
	public class BuySettlementInfoUpdater : IUpdater
	{
		private readonly BuySettlementDialogModel _buySettlementDialogModel;

		private readonly BuySettlementView _view;

		private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		private readonly SettlementOwnersModel _settlementOwnersModel;

		private readonly TierDescription _tier;

		private readonly SectorDescription _sector;

		private readonly SettlementDescription _settlement;

		private readonly RealmVersion _realmVersion;

		private bool _isInitialized;

		private readonly PointerButtonsItemModel _itemsForTooltipModel;

		public BuySettlementInfoUpdater(BuySettlementDialogModel buySettlementDialogModel, GlobalModel globalModel, BuySettlementView view, GlobalScreenContent globalScreenContent, InventoryItemViewDescriptions inventoryItemViewDescriptions, PointerButtonsItemModel itemsForTooltipModel)
		{
		}

		public void Update()
		{
		}
	}
}

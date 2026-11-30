using Core;
using Core.Updater;
using Game.Battle.DirtyCash;
using Game.Battle.EntityModel.Player;
using Models.Models.Realm;
using Models.Models.RegionUserSettlement;
using Models.Models.SettlementBonus;
using Models.Models.UnlockedVendorTreeNodes;
using Models.References;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public class TraderCellBlockUpdater : IUpdater
	{
		private readonly TraderItemMoveContext _itemMoveContext;

		private readonly BlockedSlotsModel _buyBlockedSlotsModel;

		private readonly BlockedSlotsModel _lockedTraderItemByLocationTier;

		private readonly BlockedSlotsModel _lockedTraderItemByVendorTree;

		private readonly DirtyCashModel _laptopDirtyCashModel;

		private readonly UnlockedVendorTreeNodesModel _unlockedVendorTreeNodes;

		private readonly long _playerPublicId;

		private readonly SettlementBonusModel _settlementBonusModel;

		private readonly BattleModeDescription _battleMode;

		private readonly RegionUserSettlementModel _settlementModel;

		private readonly RealmVersion _realmVersion;

		private int? _lastCoins;

		private bool _wasBlocked;

		private bool _wasLockByLocationTier;

		private bool _wasLockByVendorTree;

		private InventoryItemDescription _wasBuyItem;

		public TraderCellBlockUpdater(TraderItemMoveContext itemMoveContext, PlayerEntityModel playerEntityModel, IRegisterDisposable disposable, SettlementBonusModel settlementBonusModel, BattleModeDescription battleMode, RegionUserSettlementModel settlementModel, DirtyCashModel laptopDirtyCashModel, RealmVersion realmVersion)
		{
		}

		public void Update()
		{
		}
	}
}

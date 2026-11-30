using Content.ContentWrappers;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Game.Battle.DirtyCash;
using Models.Models.Coins;
using Models.Models.SettlementBonus;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class ItemSlotCostUpdater : UpdaterPoolItem, IUpdater
	{
		private BattleModel _battleModel;

		private PooledLoadedComponentContent<InventoryItemCostView> _inventoryItemCostView;

		private SettlementBonusModel _settlementBonusModel;

		private DirtyCashModel _dirtyCashModel;

		private IItemMoveContext _itemMoveContext;

		private bool _isBuyer;

		private long _playerPublicId;

		private IDisposableContent<InventoryItemCostView> _viewContent;

		private InventoryItemCostView _view;

		private CoinsModel _coinsModel;

		private BlockedSlotsModel _buyBlockedSlotsModel;

		private BlockedSlotsModel _lockedTraderItemByVendorTree;

		private bool _isShow;

		private int _cost;

		private bool? _enough;

		public ItemSlotCostUpdater Init(BattleModel battleModel, InventoryScreenContent inventoryScreenContent, IItemMoveContext itemMoveContext, bool isBuyer, long playerPublicId, RectTransform compositeParent)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}

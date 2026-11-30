using Core.Pool;
using Core.Updater;
using Game.Battle.DirtyCash;
using Game.Battle.Inventory;
using Models.Models.Coins;
using Models.Models.SettlementBonus;

namespace Game.Battle.Laptop.ShopBuy
{
	public class TraderCardCostUpdater : UpdaterPoolItem, IUpdater
	{
		private TraderItemMoveContext _itemMoveContext;

		private InventoryItemCostView _view;

		private SettlementBonusModel _settlementBonusModel;

		private DirtyCashModel _dirtyCashModel;

		private CoinsModel _coinsModel;

		private BlockedSlotsModel _buyBlockedSlotsModel;

		private BlockedSlotsModel _lockedByVendorTree;

		private long _playerPublicId;

		private bool _isShow;

		private int _cost;

		private bool? _enough;

		public TraderCardCostUpdater Init(BattleModel battleModel, TraderItemMoveContext itemMoveContext, InventoryItemCostView view)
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

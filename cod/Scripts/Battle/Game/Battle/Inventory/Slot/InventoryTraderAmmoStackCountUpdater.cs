using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory.DummyInventory;
using Models.Models.Coins;
using Models.Models.SettlementBonus;

namespace Game.Battle.Inventory.Slot
{
	public class InventoryTraderAmmoStackCountUpdater : UpdaterPoolItem, IUpdater
	{
		private BattleModel _battleModel;

		private SettlementBonusModel _settlementBonusModel;

		private CoinsModel _coinsModel;

		private TraderItemMoveContext _traderItemMoveContext;

		private DummyInventoryStackModel _stackModel;

		private long _playerPublicId;

		public InventoryTraderAmmoStackCountUpdater Init(BattleModel battleModel, TraderItemMoveContext traderItemMoveContext, DummyInventoryStackModel stackModel, long playerPublicId)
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

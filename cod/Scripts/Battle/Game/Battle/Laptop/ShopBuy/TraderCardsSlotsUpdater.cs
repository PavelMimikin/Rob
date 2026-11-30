using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;

namespace Game.Battle.Laptop.ShopBuy
{
	public class TraderCardsSlotsUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public TraderCardsSlotsUpdater(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InventoryScreenContent inventoryScreenContent, UpdaterPool updaterPool, List<TraderItemMoveContext> traderItemMoveContexts, TraderShowcaseView view, int inventoryEntityId, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}

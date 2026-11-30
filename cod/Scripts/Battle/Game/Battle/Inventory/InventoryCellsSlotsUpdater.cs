using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Shared.Models.Screens;

namespace Game.Battle.Inventory
{
	public class InventoryCellsSlotsUpdater : UpdaterPoolItem, IUpdater
	{
		private List<IUpdater> _updaters;

		public InventoryCellsSlotsUpdater Init(BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InventoryScreenContent inventoryScreenContent, UpdaterPool updaterPool, List<IInventoryItemMoveContext> itemMoveContexts, ScrolledCellsUiView view, CurrentInventoryModel currentInventoryModel, int inventoryEntityId, IScreenModel screenModel, IRegisterDisposable disposable)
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

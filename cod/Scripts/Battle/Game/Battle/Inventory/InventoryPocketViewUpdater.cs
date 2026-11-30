using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Models.Models.InventoryModel;

namespace Game.Battle.Inventory
{
	public class InventoryPocketViewUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public InventoryPocketViewUpdater Init(BattleModel battleModel, InventoryModels inventoryModels, IInventoryModel inventoryModel, CurrentInventoryModel currentInventoryModel, InventoryUiView inventoryUiView, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, InventoryScreenContent inventoryScreenContent, UpdaterPool updaterPool, IRegisterDisposable disposable)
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

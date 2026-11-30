using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Models.Models.InventoryModel;

namespace Game.Battle.Inventory
{
	public class InventoryEquipViewUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public InventoryEquipViewUpdater Init(InventoryModels inventoryModels, BattleModel battleModel, IInventoryModel inventoryModel, CurrentInventoryModel currentInventoryModel, InventoryUiView inventoryUiView, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, InventoryScreenContent inventoryScreenContent, IRegisterDisposable registerDisposable)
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

using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Models.Models.FurnitureLootEntityInventory;
using UnityEngine;

namespace Game.Battle.Entities.FurnitureLoot
{
	public class FurnitureLootDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private IUpdater _updater;

		public FurnitureLootDialogUpdater Init(CurrentInventoryModel.PlotLoot currentInventoryModel, FurnitureLootEntityInventoryModel inventoryModel, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, List<IUpdater> mainInputUpdaters, Transform dialogContainer, InputActions inputActions, Camera uiCamera, IRegisterDisposable registerDisposable)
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

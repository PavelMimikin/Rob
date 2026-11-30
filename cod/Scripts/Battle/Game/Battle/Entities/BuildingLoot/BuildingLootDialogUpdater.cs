using System;
using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Models.Models.WorldEntities;
using UnityEngine;

namespace Game.Battle.Entities.BuildingLoot
{
	public class BuildingLootDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private IUpdater _updater;

		public BuildingLootDialogUpdater Init(CurrentInventoryModel.PlotLoot currentInventoryModel, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, List<IUpdater> mainInputUpdaters, Transform dialogContainer, InputActions inputActions, Camera uiCamera, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private static long GetLootContainerRemoveTs(WorldEntitiesModel worldEntitiesModel, int lootEntityId)
		{
			return 0L;
		}

		private static ValueTuple<string, string> ResolveOwner(WorldEntitiesModel worldEntitiesModel, int inventoryEntityId)
		{
			return default(ValueTuple<string, string>);
		}

		void IUpdater.Update()
		{
		}
	}
}

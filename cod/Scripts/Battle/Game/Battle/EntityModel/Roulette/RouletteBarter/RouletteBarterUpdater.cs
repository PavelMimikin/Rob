using System.Collections.Generic;
using Content.ContentWrappers;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Roulette.RouletteBarter;
using Game.Battle.EntityModel.Player;
using Game.Battle.EntityModel.Roulette.RouletteInventoryDialog;
using Game.Common;
using Game.Global;
using Models.Models.InventoryModel;

namespace Game.Battle.EntityModel.Roulette.RouletteBarter
{
	public class RouletteBarterUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public RouletteBarterUpdater Init(TabData<RouletteInventoryDialogView.RouletteTab> currentTab, GlobalModel globalModel, PlayerClientModel playerClientModel, IInventoryModel playerInventory, RouletteBarterModel barterModel, PooledLoadedComponentContent<RouletteRecipeView> recipeTemplate, RouletteInventoryDialogView dialogView, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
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

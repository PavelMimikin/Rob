using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Common;

namespace Game.Battle.Builder
{
	public class BuilderViewUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public BuilderViewUpdater Init(BuilderDialogView inventoryUiView, BattleModel battleModel, InventoryModels inventoryModels, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, int inventoryEntityId, BuilderSlotsModel builderSlotsModel, IRegisterDisposable registerDisposable)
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

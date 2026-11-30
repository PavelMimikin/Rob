using System.Collections.Generic;
using ClientCore.DataModel;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.PlotLoot.Dialog.View;
using Game.Global;

namespace Game.Battle.PlotLoot.Dialog.Tabs
{
	public class PlotLootDialogCargosTabUpdater : UpdaterPoolItem, IUpdater
	{
		private PlotLootDialogModel _model;

		private GlobalModel _globalModel;

		private BattleModel _battleModel;

		private BattleScreenContent _screenContent;

		private PlotLootDialogView _view;

		private UpdaterPool _updaterPool;

		private readonly List<IUpdater> _updater;

		private readonly List<IUpdater> _dynamicUpdater;

		private IRegisterDisposable _dynamicDisposable;

		private int _currentPageIndex;

		public PlotLootDialogCargosTabUpdater Init(IDataModel inventoryDataModel, PlotLootDialogModel model, GlobalModel globalModel, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent screenContent, PlotLootDialogView view, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void CreateDynamicUpdaters()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}

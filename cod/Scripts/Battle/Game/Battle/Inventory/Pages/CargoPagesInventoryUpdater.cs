using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Trunk.Cargo;

namespace Game.Battle.Inventory.Pages
{
	public class CargoPagesInventoryUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _dynamicUpdater;

		private CargoInventoryPaginatorModel _model;

		private IBattleEntitiesModel _battleEntitiesModel;

		private BattleScreenContent _screenContent;

		private CargoInventoryTabView _cargosView;

		private UpdaterPool _updaterPool;

		private IRegisterDisposable _pageDisposable;

		private int _currentPage;

		public CargoPagesInventoryUpdater Init(CargoInventoryPaginatorModel model, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent screenContent, CargoInventoryTabView cargoCellsView, UpdaterPool updaterPool)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void CreateSlotUpdaters()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}

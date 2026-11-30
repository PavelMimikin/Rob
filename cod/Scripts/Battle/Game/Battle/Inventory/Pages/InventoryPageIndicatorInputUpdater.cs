using Core.Pool;
using Core.Updater;
using UI.Paginator;

namespace Game.Battle.Inventory.Pages
{
	public class InventoryPageIndicatorInputUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryPaginatorModel _model;

		private PaginatorView _view;

		public InventoryPageIndicatorInputUpdater Init(InventoryPaginatorModel model, PaginatorView view)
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

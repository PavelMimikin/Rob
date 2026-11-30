using ClientCore.DataModel;
using Core.Pool;
using Core.Updater;

namespace Game.Battle.Inventory.Pages
{
	public class CargoInventoryPaginatorModelUpdater : UpdaterPoolItem, IUpdater
	{
		private IDataModel _inventoryDataModel;

		private CargoInventoryPaginatorModel _model;

		private long _tickIndex;

		public CargoInventoryPaginatorModelUpdater Init(IDataModel inventoryDataModel, CargoInventoryPaginatorModel model)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void Recalculate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}

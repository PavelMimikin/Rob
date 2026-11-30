using ClientCore.DataModel;
using Core.Pool;
using Core.Updater;

namespace Game.Battle.Inventory.Pages
{
	public class ItemInventoryPaginatorModelUpdater : UpdaterPoolItem, IUpdater
	{
		private IDataModel _inventoryDataModel;

		private ItemInventoryPaginatorModel _model;

		private long _tickIndex;

		public ItemInventoryPaginatorModelUpdater Init(IDataModel inventoryDataModel, ItemInventoryPaginatorModel model)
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

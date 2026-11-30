using Core.Pool;
using Core.Updater;
using Models.Models.InventoryModel;

namespace Game.Battle.Inventory
{
	public class InventoryCellsBackgroundUpdater : UpdaterPoolItem, IUpdater
	{
		private IInventoryModel _model;

		private ScrolledCellsUiView _view;

		private int _unlockedLines;

		private int _takeOnlyLines;

		public InventoryCellsBackgroundUpdater Init(IInventoryModel model, ScrolledCellsUiView view)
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

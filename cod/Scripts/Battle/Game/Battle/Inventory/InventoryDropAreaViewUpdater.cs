using Core.Pool;
using Core.Updater;

namespace Game.Battle.Inventory
{
	public class InventoryDropAreaViewUpdater : UpdaterPoolItem, IUpdater
	{
		private DropAreaView _dropAreaView;

		private InventoryDragAndDropModel _model;

		private bool _wasDragStarted;

		public InventoryDropAreaViewUpdater Init(DropAreaView dropAreaView, InventoryDragAndDropModel model)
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

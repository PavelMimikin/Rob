using Core.Pool;
using Core.Updater;

namespace Game.Battle.Inventory
{
	public class InventoryDragAndDropUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryDragAndDropModel _model;

		public InventoryDragAndDropUpdater Init(InventoryDragAndDropModel model)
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

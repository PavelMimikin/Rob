using Core.Pool;
using Core.Updater;

namespace Game.Battle.Inventory
{
	public class InventoryDragAndDropEmptyResetUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryDragAndDropModel _model;

		public InventoryDragAndDropEmptyResetUpdater Init(InventoryDragAndDropModel model)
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

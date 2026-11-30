using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;

namespace Game.Battle.Builder
{
	public class BuilderGlowViewUpdater : UpdaterPoolItem, IUpdater
	{
		private BuilderSlotView _view;

		private BuilderSlotModel _slotModel;

		private InventoryDragAndDropModel _dragAndDropModel;

		public BuilderGlowViewUpdater Init(BuilderSlotView view, BuilderSlotModel slotModel, InventoryDragAndDropModel dragAndDropModel)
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

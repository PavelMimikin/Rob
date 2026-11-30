using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;

namespace Game.Battle.Builder
{
	public class BuilderSlotModelUpdater : UpdaterPoolItem, IUpdater
	{
		private BuilderSlotModel _slotModel;

		private InventoryModels _inventoryModels;

		private bool _isEmpty;

		private IItemMoveContext _itemMoveContext;

		private BuilderSlotView _view;

		public BuilderSlotModelUpdater Init(BuilderSlotModel slotModel, InventoryModels inventoryModels, IItemMoveContext itemMoveContext, BuilderSlotView view)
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

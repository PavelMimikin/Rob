using Core.Pool;
using Core.Updater;
using Game.Global.Inventory;
using Models.Models.InventoryItemModel;

namespace Game.Battle.Builder
{
	public class BuilderSlotIconUpdater : UpdaterPoolItem, IUpdater
	{
		private IInventoryItemModel _model;

		private BuilderSlotView _view;

		private InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		public BuilderSlotIconUpdater Init(IInventoryItemModel model, BuilderSlotView view, InventoryItemViewDescriptions inventoryItemViewDescriptions, BuilderSlotViewDescription slotViewDescription)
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

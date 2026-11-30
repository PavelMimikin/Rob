using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory.Slot;
using Game.Global.Inventory;
using Game.Global.UI;
using Models.Models.PocketSlotModel;
using Models.Models.PocketsModel;

namespace Game.Battle.Inventory
{
	public class InventoryPocketSlotIconUpdater : UpdaterPoolItem, IUpdater
	{
		private IPocketSlotModel _slotModel;

		private IPocketsModel _pocketsModel;

		private InventoryIconView _view;

		private ISlotIconView _slotIconView;

		private InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		public InventoryPocketSlotIconUpdater Init(IPocketSlotModel slotModel, IPocketsModel pocketsModel, InventoryIconView view, ISlotIconView slotIconView, InventoryItemViewDescriptions inventoryItemViewDescriptions)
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

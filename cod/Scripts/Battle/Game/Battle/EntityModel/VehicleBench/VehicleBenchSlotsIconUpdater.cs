using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Plot.VehicleBench;
using Game.Global.Inventory;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class VehicleBenchSlotsIconUpdater : UpdaterPoolItem, IUpdater
	{
		private IVehicleBenchSlotModel[] _slots;

		private VehicleBenchDialogView _uiView;

		private InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		public VehicleBenchSlotsIconUpdater Init(VehicleBenchDialogView uiView, IVehicleBenchSlotModel[] slots, InventoryItemViewDescriptions inventoryItemViewDescriptions)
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

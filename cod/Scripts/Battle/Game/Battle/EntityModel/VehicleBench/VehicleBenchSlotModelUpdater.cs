using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Plot.VehicleBench;
using Game.Battle.Inventory;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class VehicleBenchSlotModelUpdater : UpdaterPoolItem, IUpdater
	{
		private IVehicleBenchSlotModel _slotModel;

		private InventoryModels _inventoryModels;

		private IItemMoveContext _itemMoveContext;

		private VehicleBenchItemView _view;

		private bool _isEmpty;

		public VehicleBenchSlotModelUpdater Init(IVehicleBenchSlotModel slotModel, InventoryModels inventoryModels, IItemMoveContext itemMoveContext, VehicleBenchItemView view)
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

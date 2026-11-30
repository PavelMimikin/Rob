using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Models.Models.EquipSlotModel;
using Models.Models.EquipSlotsDelays;

namespace Game.Battle.Inventory.Slot
{
	public class InventoryItemDelayLockUpdater : UpdaterPoolItem, IUpdater
	{
		private IEquipSlotModel _equipSlotModel;

		private EquipSlotsDelaysModel _equipSlotsDelaysModel;

		private INow _now;

		private InventoryItemDelayLockView _view;

		public InventoryItemDelayLockUpdater Init(IEquipSlotModel equipSlotModel, EquipSlotsDelaysModel equipSlotsDelaysModel, INow now, InventoryItemDelayLockView view)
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

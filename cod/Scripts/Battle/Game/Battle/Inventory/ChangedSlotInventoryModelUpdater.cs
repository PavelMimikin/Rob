using Core.Pool;
using Core.Updater;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public class ChangedSlotInventoryModelUpdater : UpdaterPoolItem, IUpdater
	{
		private IInventorySlotModel _slotModel;

		private ChangedSlotsInventoryModel _model;

		private InventoryItemDescription _currentItem;

		private int _amount;

		public ChangedSlotInventoryModelUpdater Init(IInventorySlotModel slotModel, ChangedSlotsInventoryModel model)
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

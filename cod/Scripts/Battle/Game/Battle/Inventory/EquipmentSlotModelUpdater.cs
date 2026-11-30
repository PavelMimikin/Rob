using Core.Pool;
using Core.Updater;
using Models.Models.EquipSlotModel;

namespace Game.Battle.Inventory
{
	public class EquipmentSlotModelUpdater : UpdaterPoolItem, IUpdater
	{
		private IEquipSlotModel _slotModel;

		private InventoryModels _inventoryModels;

		private IItemMoveContext _itemMoveContext;

		private InventoryItemView _view;

		private bool _isEmpty;

		public EquipmentSlotModelUpdater Init(IEquipSlotModel slotModel, InventoryModels inventoryModels, InventoryItemView view, IItemMoveContext itemMoveContext)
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

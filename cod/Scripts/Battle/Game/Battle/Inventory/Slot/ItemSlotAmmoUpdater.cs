using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global.Inventory;
using Models.Models.AmmoModel;
using Models.Models.InventoryItemModel;

namespace Game.Battle.Inventory.Slot
{
	public class ItemSlotAmmoUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryItemTypeViewDescriptions _inventoryItemTypeViewDescriptions;

		private IInventoryItemModel _model;

		private IAmmoModel _ammoModel;

		private InventoryItemAmmoView _view;

		private ItemAmmoType _itemAmmoType;

		private bool? _isActive;

		private int? _ammoCount;

		public ItemSlotAmmoUpdater Init(GlobalScreenContent globalScreenContent, IInventoryItemModel model, IAmmoModel ammoModel, InventoryItemAmmoView view, ItemAmmoType itemAmmoType)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private string GetAmmoSymbol()
		{
			return null;
		}

		void IUpdater.Update()
		{
		}
	}
}

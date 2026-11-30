using Core.Updater;
using Models.Models.AmmoModel;
using Models.Models.InventoryItemModel;

namespace Game.Battle.Inventory.Slot
{
	public class InventoryItemAmmoMaxUpdater : IUpdater
	{
		private readonly IInventoryItemModel _model;

		private readonly IAmmoModel _ammoModel;

		private readonly GroupsInventoryItemsModel _groupsInventoryItemsModel;

		private InventoryItemAmmoMaxView _view;

		private int? _ammoCount;

		private int? _ammoCountMax;

		private bool? _isActive;

		public InventoryItemAmmoMaxUpdater(IInventoryItemModel model, IAmmoModel ammoModel, GroupsInventoryItemsModel groupsInventoryItemsModel, InventoryItemAmmoMaxView view)
		{
		}

		public void Update()
		{
		}
	}
}

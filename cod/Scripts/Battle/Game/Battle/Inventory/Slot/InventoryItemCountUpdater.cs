using Core.Pool;
using Core.Updater;
using Models.Models.InventoryItemModel;
using Models.Models.InventoryStackModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory.Slot
{
	public class InventoryItemCountUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryItemCountView _view;

		private IInventoryItemModel _itemModel;

		private IInventoryStackModel _stackModel;

		private int? _count;

		private bool? _isActive;

		public InventoryItemCountUpdater Init(IInventoryItemModel itemModel, IInventoryStackModel stackModel, InventoryItemCountView view)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private string GetTextValue(InventoryItemDescription itemDescription, IInventoryStackModel stackModel)
		{
			return null;
		}

		void IUpdater.Update()
		{
		}
	}
}

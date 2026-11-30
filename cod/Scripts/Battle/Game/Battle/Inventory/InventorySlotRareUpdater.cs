using Core.Pool;
using Core.Updater;
using Game.Global.UI;
using Models.Models.InventoryItemModel;

namespace Game.Battle.Inventory
{
	public class InventorySlotRareUpdater : UpdaterPoolItem, IUpdater
	{
		private IInventoryItemModel _itemModel;

		private IItemRareView _view;

		public InventorySlotRareUpdater Init(IInventoryItemModel itemModel, IItemRareView view)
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

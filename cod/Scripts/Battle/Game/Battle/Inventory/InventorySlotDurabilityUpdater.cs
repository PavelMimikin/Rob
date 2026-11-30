using Core.Pool;
using Core.Updater;
using Game.Global.UI;
using Models.Models.DurabilityModel;
using Models.Models.InventoryItemModel;

namespace Game.Battle.Inventory
{
	public class InventorySlotDurabilityUpdater : UpdaterPoolItem, IUpdater
	{
		private IInventoryItemModel _itemModel;

		private IDurabilityModel _durabilityModel;

		private IItemDurabilityView _view;

		private bool _visible;

		public InventorySlotDurabilityUpdater Init(IInventoryItemModel itemModel, IDurabilityModel durabilityModel, IItemDurabilityView view)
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

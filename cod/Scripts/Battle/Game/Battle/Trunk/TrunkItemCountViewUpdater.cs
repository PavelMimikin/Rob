using Core.Pool;
using Core.Updater;
using Models.Models.CargoInventory;
using Models.Models.InventoryModel;

namespace Game.Battle.Trunk
{
	public class TrunkItemCountViewUpdater : UpdaterPoolItem, IUpdater
	{
		private CargoInventoryModel _cargoInventoryModel;

		private IInventoryModel _inventoryModel;

		private TrunkDialogView _trunkUIView;

		private int _cargosCount;

		private int _itemsCount;

		public TrunkItemCountViewUpdater Init(CargoInventoryModel cargoInventoryModel, IInventoryModel inventoryModel, TrunkDialogView trunkUIView)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateItems(int newItemsCount)
		{
		}

		private int GetItemsCount()
		{
			return 0;
		}

		private void UpdateCargos(int newCargosCount)
		{
		}

		private int GetCargosCount()
		{
			return 0;
		}

		void IUpdater.Update()
		{
		}
	}
}

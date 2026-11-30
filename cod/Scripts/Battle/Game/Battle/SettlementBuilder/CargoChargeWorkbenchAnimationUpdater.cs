using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Models.Models.CargoChargeWorkbench;

namespace Game.Battle.SettlementBuilder
{
	public class CargoChargeWorkbenchAnimationUpdater : UpdaterPoolItem, IUpdater
	{
		private CargoChargeWorkbenchView _view;

		private InventoryDialogModel _inventoryDialogModel;

		private int _entityId;

		private CargoChargeWorkbenchModel _model;

		private bool _isOpened;

		private bool _isWorking;

		public CargoChargeWorkbenchAnimationUpdater Init(CargoChargeWorkbenchView view, InventoryDialogModel inventoryDialogModel, int entityId, CargoChargeWorkbenchModel model)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private bool IsOpened()
		{
			return false;
		}

		void IUpdater.Update()
		{
		}
	}
}

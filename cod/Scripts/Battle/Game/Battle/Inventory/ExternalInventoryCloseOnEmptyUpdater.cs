using Core.Pool;
using Core.Updater;

namespace Game.Battle.Inventory
{
	public class ExternalInventoryCloseOnEmptyUpdater : UpdaterPoolItem, IUpdater
	{
		private BusySlotsModel _busySlotsModel;

		private InventoryDialogModel _dialogModel;

		private bool _wasEmptyWhenOpened;

		public ExternalInventoryCloseOnEmptyUpdater Init(InventoryDialogModel dialogModel, BusySlotsModel busySlotsModel)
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

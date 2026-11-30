using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Plot;
using Game.Battle.Inventory;

namespace Game.Battle.Entities.Plot.Dialog
{
	public class MoneyLaunderingDirtyCashUpdater : UpdaterPoolItem, IUpdater
	{
		private MoneyLaunderingConversionView _view;

		private InventoryDragAndDropModel _dragDrop;

		private ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel;

		private bool _isDragStarted;

		public MoneyLaunderingDirtyCashUpdater Init(MoneyLaunderingConversionView view, InventoryDragAndDropModel dragDrop, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel)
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

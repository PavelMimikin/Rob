using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Models.Models.MoneyWorkbenchModel;

namespace Game.Battle.Entities.Plot.Dialog
{
	public class MoneyLaunderingCloseOnPoopPileUpdater : UpdaterPoolItem, IUpdater
	{
		private IMoneyWorkbenchModel _moneyWorkbenchModel;

		private InventoryDialogModel _inventoryDialogModel;

		public MoneyLaunderingCloseOnPoopPileUpdater Init(IMoneyWorkbenchModel moneyWorkbenchModel, InventoryDialogModel inventoryDialogModel)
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

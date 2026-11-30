using ClientCore.DataModel;
using Core.Pool;
using Core.Updater;

namespace Game.Battle.Buyer
{
	public class BuyerDialogModelUpdater : UpdaterPoolItem, IUpdater
	{
		private IDataModel _buyerInventoryDataModel;

		private BuyerDialogModel _buyerDialogModel;

		private long _dataTickIndex;

		public BuyerDialogModelUpdater Init(IDataModel buyerInventoryDataModel, BuyerDialogModel buyerDialogModel)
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

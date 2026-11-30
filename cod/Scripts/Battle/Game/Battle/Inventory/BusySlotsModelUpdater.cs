using Core.Pool;
using Core.Updater;

namespace Game.Battle.Inventory
{
	public class BusySlotsModelUpdater : UpdaterPoolItem, IUpdater
	{
		private ChangedSlotsInventoryModel _changedSlotsModel;

		private BusySlotsModel _busySlotsModel;

		public BusySlotsModelUpdater Init(ChangedSlotsInventoryModel changedSlotsModel, BusySlotsModel busySlotsModel)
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

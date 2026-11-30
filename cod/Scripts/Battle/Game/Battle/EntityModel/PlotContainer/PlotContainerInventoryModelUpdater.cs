using Core;
using Core.Pool;
using Core.Updater;

namespace Game.Battle.EntityModel.PlotContainer
{
	public class PlotContainerInventoryModelUpdater : IUpdater
	{
		private readonly IUpdater _changedSlotsInventoryModelUpdater;

		private readonly IUpdater _busySlotsModelUpdater;

		public PlotContainerInventoryModelUpdater(PlotContainerInventoryEntityModel entityModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}

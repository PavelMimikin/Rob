using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.StorageBox.Models;

namespace Game.Battle.EntityModel.StorageBox.Updaters
{
	public class StorageBoxInventoryModelUpdater : IUpdater
	{
		private readonly IUpdater _changedSlotsInventoryModelUpdater;

		private readonly IUpdater _busySlotsModelUpdater;

		public StorageBoxInventoryModelUpdater(StorageBoxInventoryEntityModel entityModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}

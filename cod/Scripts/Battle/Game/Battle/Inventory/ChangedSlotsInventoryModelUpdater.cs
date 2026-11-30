using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Models.Models.InventorySlotsModel;

namespace Game.Battle.Inventory
{
	public class ChangedSlotsInventoryModelUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private ChangedSlotsInventoryModel _model;

		public ChangedSlotsInventoryModelUpdater Init(IInventorySlotsModel slots, ChangedSlotsInventoryModel model, UpdaterPool updaterPool, IRegisterDisposable disposable)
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

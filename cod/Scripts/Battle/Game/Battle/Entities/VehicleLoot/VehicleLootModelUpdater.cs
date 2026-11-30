using System.Collections.Generic;
using ClientCore.DataTickModel;
using ClientCore.Time;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.VehicleLoot;

namespace Game.Battle.Entities.VehicleLoot
{
	public class VehicleLootModelUpdater : UpdaterPoolItem, IUpdater
	{
		private VehicleLootClientModel _client;

		private readonly List<IUpdater> _noDataUpdaters;

		private readonly List<IUpdater> _dataUpdaters;

		public VehicleLootModelUpdater Init(VehicleLootEntityModel entityModel, IDataTickModel dataTickModel, TimeModel time, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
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

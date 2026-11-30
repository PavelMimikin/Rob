using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.VehicleLoot;

namespace Game.Battle.Entities.VehicleLoot
{
	public class VehicleLootEnabledViewUpdater : UpdaterPoolItem, IUpdater
	{
		private VehicleLootView _view;

		private EntityDataStateModel _dataState;

		public VehicleLootEnabledViewUpdater Init(VehicleLootView view, EntityDataStateModel dataState)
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

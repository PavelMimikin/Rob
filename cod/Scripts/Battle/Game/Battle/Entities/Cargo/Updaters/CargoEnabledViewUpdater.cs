using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Cargo;

namespace Game.Battle.Entities.Cargo.Updaters
{
	public class CargoEnabledViewUpdater : UpdaterPoolItem, IUpdater
	{
		private CargoView _view;

		private EntityDataStateModel _dataState;

		public CargoEnabledViewUpdater Init(CargoView view, EntityDataStateModel dataState)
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

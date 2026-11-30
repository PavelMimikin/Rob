using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Cargo;
using Models.Models.BuildingCargoModel;

namespace Game.Battle.Entities.Building.Updaters
{
	public class BuildingCargoVisibleUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private IBuildingCargoModel _cargoModel;

		private CargoView _view;

		public BuildingCargoVisibleUpdater Init(IBuildingCargoModel cargoModel, CargoView view)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		public void Stop()
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}

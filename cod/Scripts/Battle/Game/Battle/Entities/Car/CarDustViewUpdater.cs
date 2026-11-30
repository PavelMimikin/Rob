using Models.Models.VehicleDirtLevel;

namespace Game.Battle.Entities.Car
{
	public class CarDustViewUpdater : LODUpdater
	{
		private readonly VehicleDirtLevelModel _dirtLevelModel;

		private readonly CarMaterialView _view;

		private float _dustHeight;

		public CarDustViewUpdater(VehicleDirtLevelModel dirtLevelModel, CarMaterialView view)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}

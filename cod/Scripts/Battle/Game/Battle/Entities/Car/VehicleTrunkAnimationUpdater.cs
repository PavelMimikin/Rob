using Core.Updater;
using Game.Battle.EntityModel.Vehicles.Views;

namespace Game.Battle.Entities.Car
{
	public class VehicleTrunkAnimationUpdater : IUpdater
	{
		private readonly VehicleEntityView _vehicleEntityEntityEditor;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly int _vehicleId;

		public VehicleTrunkAnimationUpdater(VehicleEntityView vehicleEntityEntityEditor, IBattleEntitiesModel battleEntitiesModel, int vehicleId)
		{
		}

		public void Update()
		{
		}

		private bool IsTrunkOpened(int id)
		{
			return false;
		}
	}
}

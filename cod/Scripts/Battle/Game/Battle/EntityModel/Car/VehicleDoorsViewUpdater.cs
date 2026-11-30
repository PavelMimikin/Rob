using AK.Wwise;
using Core.Updater;
using Game.Battle.EntityModel.Vehicles.Views;
using Models.Models.PrimitiveModel;
using Models.Models.VehicleSeats;

namespace Game.Battle.EntityModel.Car
{
	public class VehicleDoorsViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public VehicleDoorsViewUpdater(CharacterInVehiclesModel characterInVehiclesModel, VehicleSeatsModel seatsModel, IPrimitiveModel<bool> isWarpedModel, VehicleEntityView editor, Event doorSound)
		{
		}

		public void Update()
		{
		}
	}
}

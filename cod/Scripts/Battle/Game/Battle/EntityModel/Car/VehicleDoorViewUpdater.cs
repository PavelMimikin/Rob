using AK.Wwise;
using Core.Updater;
using Game.Battle.EntityModel.Vehicles.Views;
using Models.Models.PrimitiveModel;
using Models.Models.VehicleSeats;
using Models.References.Vehicle.Seat;

namespace Game.Battle.EntityModel.Car
{
	public class VehicleDoorViewUpdater : IUpdater
	{
		private readonly int _index;

		private readonly VehicleSeatSlotDescription _carSeatSlotDescription;

		private readonly VehicleSeatsModel _carSeatsModel;

		private readonly IPrimitiveModel<bool> _isWarpedModel;

		private readonly VehicleEntityView _vehicleEntityEntityEditor;

		private readonly Event _soundEvent;

		private bool _isOccupied;

		public VehicleDoorViewUpdater(int index, CharacterInVehiclesModel characterInVehiclesModel, VehicleSeatSlotDescription carSeatSlotDescription, VehicleSeatsModel carSeatsModel, IPrimitiveModel<bool> isWarpedModel, VehicleEntityView vehicleEntityEntityEditor, Event soundEvent)
		{
		}

		public void Update()
		{
		}
	}
}

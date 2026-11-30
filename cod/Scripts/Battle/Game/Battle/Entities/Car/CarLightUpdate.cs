using Models.Models.CarDriveInput;
using Models.Models.VehicleSeats;

namespace Game.Battle.Entities.Car
{
	public class CarLightUpdate : LODUpdater
	{
		private readonly CarHeadlightsView _view;

		private readonly VehicleSeatsModel _carSeatsModel;

		private readonly CarDriveInputModel _driveInput;

		private readonly float _breakLightSpeed;

		private bool _isBraking;

		private float _brakingProgress;

		private bool IsReverseGear
		{
			get
			{
				return false;
			}
		}

		public CarLightUpdate(CarHeadlightsView view, VehicleSeatsModel carSeatsModel, CarDriveInputModel driveInput, float breakLightSpeed)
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

		private void UpdateBrakeLight()
		{
		}
	}
}

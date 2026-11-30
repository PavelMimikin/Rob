using Models.Models.CarSteering;
using Models.Models.CarSteeringSettings;

namespace Game.Battle.Entities.Car.Updaters
{
	public class CarSteeringWheelViewUpdater : LODUpdater
	{
		private readonly CarSteeringModel _carSteering;

		private readonly VehicleAnimationView _vehicleAnimationView;

		private readonly CarSteeringSettingsModel _steeringSettings;

		private float _t;

		public CarSteeringWheelViewUpdater(CarSteeringModel carSteering, VehicleAnimationView vehicleAnimationView, CarSteeringSettingsModel steeringSettings)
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

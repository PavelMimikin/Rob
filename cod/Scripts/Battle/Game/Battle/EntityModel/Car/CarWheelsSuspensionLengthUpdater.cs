using Game.Battle.EntityModel.Car.Wheel;
using Models.Models.VehicleSuspensionSettings;

namespace Game.Battle.EntityModel.Car
{
	public class CarWheelsSuspensionLengthUpdater : LODUpdater
	{
		private readonly CarClientModel _clientModel;

		private readonly VehicleSuspensionSettingsModel _suspensionSettings;

		private readonly float _speed;

		public CarWheelsSuspensionLengthUpdater(CarClientModel clientModel, VehicleSuspensionSettingsModel suspensionSettings)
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

		private void UpdateRightWheelSpring(CarAxleClientModel carAxleClientModel, float value)
		{
		}

		private void UpdateLeftWheelSpring(CarAxleClientModel carAxleClientModel, float value)
		{
		}
	}
}

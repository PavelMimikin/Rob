using Models.Models.TickDataModels.Vehicle.Wheel;

namespace Models.Models.TickDataModels.Helicopter.Wheel
{
	public class HelicopterWheelTickDataModel
	{
		public readonly VehicleWheelGroundTickDataModel WheelGroundTickData;

		public readonly VehicleWheelLinkTickDataModel WheelLinkTickData;

		public readonly VehicleWheelSuspensionTickDataModel WheelSuspensionTickData;

		public readonly VehicleWheelSuspensionLimitTickDataModel WheelSuspensionLimitTickData;

		public readonly VehicleWheelLoadTickDataModel WheelLoadTickData;

		public readonly HelicopterWheelFrictionTickDataModel WheelFrictionTickData;
	}
}

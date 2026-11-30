using Models.Models.TickDataModels.Vehicle.Wheel;

namespace Models.Models.TickDataModels.Car.Wheel
{
	public class CarWheelTickDataModel
	{
		public readonly VehicleWheelGroundTickDataModel WheelGroundTickData;

		public readonly VehicleWheelLoadTickDataModel WheelLoadTickData;

		public readonly VehicleWheelLinkTickDataModel WheelLinkTickData;

		public readonly VehicleWheelSuspensionLimitTickDataModel WheelSuspensionLimitTickData;

		public readonly VehicleWheelSuspensionTickDataModel WheelSuspensionTickData;

		public readonly CarWheelFrictionTickDataModel WheelFrictionTickData;

		public readonly CarWheelBurnoutStateTickDataModel WheelBurnoutTickData;
	}
}

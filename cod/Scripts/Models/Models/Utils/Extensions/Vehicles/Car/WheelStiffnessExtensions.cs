using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.TickDataModels.Vehicle.Wheel;

namespace Models.Utils.Extensions.Vehicles.Car
{
	public static class WheelStiffnessExtensions
	{
		public static float CalculateLongStiffnessForWheel(CarWheelFrictionTickDataModel wheelFrictionTickData, VehicleWheelGroundTickDataModel wheelGroundTickData)
		{
			return 0f;
		}

		public static float CalculateLatStiffnessForWheel(CarWheelFrictionTickDataModel wheelFrictionTickData, VehicleWheelGroundTickDataModel wheelGroundTickData)
		{
			return 0f;
		}

		public static float CalculateBlockStiffnessForWheel(CarWheelFrictionTickDataModel wheelFrictionTickData, VehicleWheelGroundTickDataModel wheelGroundTickData)
		{
			return 0f;
		}

		private static float CalculateStiffnessForWheel(float baseStiffness, bool isGroundWithLargeSlope, byte groundContactSurfaceType)
		{
			return 0f;
		}
	}
}

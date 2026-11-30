using System;
using Models.Models.TickDataModels.Vehicle.Wheel;

namespace Models.Utils.Extensions.Vehicles.Car
{
	public static class CarControllerGroundedStateExtensions
	{
		public static bool IsCarGroundedWithNormalSlope(ReadOnlySpan<VehicleWheelGroundTickDataModel> wheels)
		{
			return false;
		}

		public static bool IsAtLeastOneWheelTouchGroundWithNormalSlope(ReadOnlySpan<VehicleWheelGroundTickDataModel> wheels)
		{
			return false;
		}
	}
}

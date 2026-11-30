using System;

namespace Models.Utils.Extensions.Vehicles.Car
{
	public static class CarSlipParamsExtensions
	{
		public static ValueTuple<CarSlipRatioType, float, int> CalculateSlipRatio(float wheelLinearVelocityZ, float wheelAngularLinearVelocityZ, float maxSlipRatio, bool isBlocked, bool isBurnoutInner, bool isBurnoutOuter)
		{
			return default(ValueTuple<CarSlipRatioType, float, int>);
		}

		public static ValueTuple<float, int> CalculateSlipAngle(float wheelLinearVelocityZ, float wheelLinearVelocityX)
		{
			return default(ValueTuple<float, int>);
		}
	}
}

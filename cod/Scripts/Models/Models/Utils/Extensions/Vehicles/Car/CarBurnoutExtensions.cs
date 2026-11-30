using System.Runtime.CompilerServices;
using Models.References.Car;

namespace Models.Utils.Extensions.Vehicles.Car
{
	public static class CarBurnoutExtensions
	{
		public static int GetRotationAxisWheelIndex(float steeringAngle, CarDescription description)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetRotationAxisPairWheelIndex(int rotationAxisWheelIndex)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsRotationAxisOnForwardWheels(int rotationAxisWheelIndex)
		{
			return false;
		}
	}
}

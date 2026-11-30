using System.Runtime.CompilerServices;
using Models.References.Car;

namespace Models.Utils.Extensions.Vehicles.Car
{
	public static class CarParkingExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool InProcess(long parkingOverTs)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsOver(long now, long parkingOverTs)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long CalculateOverTsOnStart(CarDescription description, long now)
		{
			return 0L;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long CalculateOverTsOnStop()
		{
			return 0L;
		}
	}
}

using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.Vehicle;

namespace Models.Utils.Extensions.Vehicles
{
	public static class VehicleTeleportExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetTeleportRequestFromBottomPoint(VehicleModel vehicle, [In][IsReadOnly] ref Vector3 bottomPoint, [In][IsReadOnly] ref Quaternion targetOrientation)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 CalculateTeleportPositionFromBottomPoint(VehicleModel vehicle, [In][IsReadOnly] ref Vector3 bottomPoint, [In][IsReadOnly] ref Quaternion targetOrientation)
		{
			return default(Vector3);
		}
	}
}

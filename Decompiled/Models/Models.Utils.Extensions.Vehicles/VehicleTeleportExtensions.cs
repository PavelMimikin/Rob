using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Models.Vehicle;

namespace Models.Utils.Extensions.Vehicles;

public static class VehicleTeleportExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void SetTeleportRequestFromBottomPoint(VehicleModel vehicle, in Vector3 bottomPoint, in Quaternion targetOrientation)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 CalculateTeleportPositionFromBottomPoint(VehicleModel vehicle, in Vector3 bottomPoint, in Quaternion targetOrientation)
	{
		return default;
	}
}

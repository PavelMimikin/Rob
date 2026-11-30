using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.LookDirection;
using Models.Models.ReplicatedLookDirection;

namespace Models.Utils.Extensions
{
	public static class LookDirectionExtensions
	{
		public static void Set(Vector3 direction, LookDirectionModel lookDirectionModel, ReplicatedLookDirectionModel replicatedLookDirectionModel)
		{
		}

		public static void Set(float yaw, float pitch, LookDirectionModel lookDirectionModel, ReplicatedLookDirectionModel replicatedLookDirectionModel)
		{
		}

		private static void Set([In][IsReadOnly] ref Vector3 lookDirection, float yaw, float pitch, LookDirectionModel lookDirectionModel, ReplicatedLookDirectionModel replicatedLookDirectionModel)
		{
		}

		public static Vector3 CalculateDirection(float yaw, float pitch)
		{
			return default(Vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float CalculateYaw(float x, float z)
		{
			return 0f;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float CalculatePitch(float y)
		{
			return 0f;
		}
	}
}

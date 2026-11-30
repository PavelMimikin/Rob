using System.Runtime.CompilerServices;
using Models.References.KinematicObject;

namespace Models.Utils.Extensions.Kinematic.KinematicObjectsController
{
	public static class KinematicObjectsControllerTimeExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float CalculateNormalizedTime(long now, KinematicObjectsControllerDescription description, KinematicObjectMovementStateDescription state, long transitionEndTs)
		{
			return 0f;
		}

		public static float CalculateNormalizedTime(long now, KinematicObjectMovementStateDescription state, long transitionEndTs, long transitionDuration)
		{
			return 0f;
		}

		public static float CalculateNormalizedTimeForTransition(long now, KinematicObjectMovementStateDescription state, long transitionEndTs, long transitionDuration)
		{
			return 0f;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float CalculateNormalizedTimeForState(KinematicObjectMovementStateDescription state)
		{
			return 0f;
		}
	}
}

using System.Runtime.CompilerServices;
using Models.Models.KinematicObjectsControllerStateModel;
using Models.References.KinematicObject;

namespace Models.Utils.Extensions.Kinematic.KinematicObjectsController
{
	public static class KinematicObjectsControllerStateExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool InTransition(long transitionEndTs)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool InTransition(IKinematicObjectsControllerStateModel model)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsInState(IKinematicObjectsControllerStateModel model, KinematicObjectMovementStateDescription state)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsInTransitionToState(IKinematicObjectsControllerStateModel model, KinematicObjectMovementStateDescription state)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void InstantTransition(IKinematicObjectsControllerStateModel model, KinematicObjectMovementStateDescription state)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void StartTransition(IKinematicObjectsControllerStateModel model, KinematicObjectsControllerDescription description, KinematicObjectMovementStateDescription state, long transitionStartTs)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void StopTransition(IKinematicObjectsControllerStateModel model)
		{
		}
	}
}

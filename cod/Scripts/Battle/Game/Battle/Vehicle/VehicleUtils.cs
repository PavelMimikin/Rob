using System.Numerics;
using Game.Battle.Map;
using Models.Models.VehicleTransform;
using Models.References.Vehicle;
using Models.Timeline;
using Models.Timeline.Data.Internal;

namespace Game.Battle.Vehicle
{
	public static class VehicleUtils
	{
		public static MapMarkerType GetVehicleMarkerType(VehicleTypeDescription vehicleTypeDescription, bool isPlayerVehicle)
		{
			return MapMarkerType.Player;
		}

		public static bool TryGetVehicleSimulatedPivotTransform<T>(long simulatedTickIndex, TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, TimelineDelegates.Interpolation<T> interpolation, TimelineDelegates.CastToPhysicsBodyData<T> castToPhysicsBodyData, VehicleTransformModel vehicleTransform, out Vector3 pivotPosition, out Quaternion pivotOrientation) where T : struct
		{
			pivotPosition = default(Vector3);
			pivotOrientation = default(Quaternion);
			return false;
		}

		private static bool TryGetVehicleSimulatedTimelineData<T>(long simulatedTickIndex, TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, TimelineDelegates.Interpolation<T> interpolation, out T simulatedData) where T : struct
		{
			simulatedData = default(T);
			return false;
		}
	}
}

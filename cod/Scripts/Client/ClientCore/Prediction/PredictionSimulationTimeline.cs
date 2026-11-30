using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Timeline;
using Models.Timeline.Data.Internal;

namespace ClientCore.Prediction
{
	public static class PredictionSimulationTimeline
	{
		public static void GetLatestStateForTickIndex<T>(TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, long tickIndex, TimelineDelegates.Interpolation<T> interpolation, out T result) where T : struct
		{
			result = default(T);
		}

		public static void UpdateState<T>(TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, long tickIndex, long subTickIndex, long stateTs, [In][IsReadOnly] ref T data) where T : struct
		{
		}

		public static void GetStateForTs<T>(TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, long ts, TimelineDelegates.Interpolation<T> interpolation, out T result) where T : struct
		{
			result = default(T);
		}

		public static bool HasDataForTs<T>(TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, long ts) where T : struct
		{
			return false;
		}

		private static void AssertEmptyTimeline<T>(TimelineSnapshotsData<T> snapshots) where T : struct
		{
		}

		private static void AssertLatestStateContainsDataForTickIndex<T>(TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, long tickIndex) where T : struct
		{
		}

		private static void AssertTsOutOfRange<T>(TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, long ts) where T : struct
		{
		}

		private static void AssertExtrapolationRange<T>(TimelineSnapshotsData<T> snapshots, long tickIndex) where T : struct
		{
		}

		private static void AssertNewExtrapolation<T>(TimelineExtrapolationsData<T> extrapolations, long tickIndex, long subTickIndex, long stateTs) where T : struct
		{
		}
	}
}

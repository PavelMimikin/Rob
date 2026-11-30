using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Timeline.Data.Internal;

namespace Models.Timeline
{
	public static class TimelineExtrapolations
	{
		private const int _baseSnapshotDataPointer = 0;

		private const int _subTicksMaxCount = 3;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static TimelineExtrapolationsData<T> BuildData<T>(int capacity = 32) where T : struct
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ClearData<T>(TimelineExtrapolationsData<T> data) where T : struct
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static int CalculateDataCapacityByTicksCapacity(int capacity)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsEmpty<T>(TimelineExtrapolationsData<T> extrapolationsData) where T : struct
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Count<T>(TimelineExtrapolationsData<T> extrapolationsData) where T : struct
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long BaseSnapshotTickIndex<T>(TimelineExtrapolationsData<T> extrapolationsData) where T : struct
		{
			return 0L;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long LatestExtrapolationTickIndex<T>(TimelineExtrapolationsData<T> extrapolationsData) where T : struct
		{
			return 0L;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long LatestExtrapolationSubTickIndex<T>(TimelineExtrapolationsData<T> extrapolationsData) where T : struct
		{
			return 0L;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long BaseSnapshotStateTs<T>(TimelineExtrapolationsData<T> extrapolationsData) where T : struct
		{
			return 0L;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long LatestExtrapolationStateTs<T>(TimelineExtrapolationsData<T> extrapolationsData) where T : struct
		{
			return 0L;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetSubTickCountForTickIndex<T>(TimelineExtrapolationsData<T> extrapolationsData, long tickIndex) where T : struct
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static ref TimelineExtrapolationTickData LatestExtrapolationTickData<T>(TimelineExtrapolationsData<T> extrapolationsData) where T : struct
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static ref TimelineInternalData LatestExtrapolationInternalData<T>(TimelineExtrapolationsData<T> extrapolationsData) where T : struct
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static ref T GetLatestExtrapolationDataForTick<T>(TimelineExtrapolationsData<T> extrapolationsData, ref TimelineExtrapolationTickData data) where T : struct
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static ref TimelineInternalData GetLatestExtrapolationInternalDataForTick<T>(TimelineExtrapolationsData<T> extrapolationsData, ref TimelineExtrapolationTickData data) where T : struct
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static ref T GetSubTickExtrapolationDataForExtrapolationTickByIndex<T>(TimelineExtrapolationsData<T> extrapolationsData, ref TimelineExtrapolationTickData data, long subTickIndex) where T : struct
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static ref TimelineInternalData GetSubTickExtrapolationInternalDataForExtrapolationTickByIndex<T>(TimelineExtrapolationsData<T> extrapolationsData, ref TimelineExtrapolationTickData data, long subTickIndex) where T : struct
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T GetLatestExtrapolationAtTickIndex<T>(TimelineExtrapolationsData<T> extrapolationsData, long tickIndex) where T : struct
		{
			throw null;
		}

		public static void GetExtrapolationByTs<T>(TimelineExtrapolationsData<T> extrapolationsData, long ts, TimelineDelegates.Interpolation<T> interpolation, out T result) where T : struct
		{
			result = default(T);
		}

		public static void StartNewExtrapolation<T>(TimelineExtrapolationsData<T> extrapolationsData, long baseSnapshotTickIndex, long baseSnapshotStateTs, [In][IsReadOnly] ref T baseSnapshotData) where T : struct
		{
		}

		public static void Add<T>(TimelineExtrapolationsData<T> extrapolationsData, long tickIndex, long stateTs, [In][IsReadOnly] ref T data) where T : struct
		{
		}

		private static void AddTick<T>(TimelineExtrapolationsData<T> extrapolationsData, long tickIndex, long stateTs, [In][IsReadOnly] ref T data) where T : struct
		{
		}

		private static void AddSubTick<T>(TimelineExtrapolationsData<T> extrapolationsData, long tickIndex, long stateTs, [In][IsReadOnly] ref T data) where T : struct
		{
		}

		public static void Restart<T>(TimelineExtrapolationsData<T> extrapolationsData, long tickIndex, [In][IsReadOnly] ref T data) where T : struct
		{
		}

		private static void AssertSubDataIndex(long index, int count)
		{
		}

		private static void AssertExtrapolationNotStarted<T>(TimelineExtrapolationsData<T> extrapolationsData) where T : struct
		{
		}

		private static void AssertExistExtrapolation<T>(TimelineExtrapolationsData<T> extrapolationsData, long tickIndex) where T : struct
		{
		}

		private static void AssertExtrapolationTs<T>(TimelineExtrapolationsData<T> extrapolationsData, long ts) where T : struct
		{
		}

		private static void AssertAddTickIndex<T>(TimelineExtrapolationsData<T> extrapolationsData, long tickIndex) where T : struct
		{
		}

		private static void AssertAddNextDataStateTs<T>(TimelineExtrapolationsData<T> extrapolationsData, long stateTs) where T : struct
		{
		}

		private static void AssertAddSubTickLimit<T>(TimelineExtrapolationsData<T> extrapolationsData, long tickIndex) where T : struct
		{
		}
	}
}

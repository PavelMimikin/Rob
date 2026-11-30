using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Timeline.Data.Internal;

namespace Models.Timeline
{
	public static class TimelineSnapshots
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static TimelineSnapshotsData<T> BuildData<T>(int capacity = 32) where T : struct
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ClearData<T>(TimelineSnapshotsData<T> data) where T : struct
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsEmpty<T>(TimelineSnapshotsData<T> snapshotsData) where T : struct
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Count<T>(TimelineSnapshotsData<T> snapshotsData) where T : struct
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long OldestSnapshotTickIndex<T>(TimelineSnapshotsData<T> snapshotsData) where T : struct
		{
			return 0L;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long LatestSnapshotTickIndex<T>(TimelineSnapshotsData<T> snapshotsData) where T : struct
		{
			return 0L;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long OldestSnapshotStateTs<T>(TimelineSnapshotsData<T> snapshotsData) where T : struct
		{
			return 0L;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long LatestSnapshotStateTs<T>(TimelineSnapshotsData<T> snapshotsData) where T : struct
		{
			return 0L;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static int PointerToLatestSnapshot<T>(TimelineSnapshotsData<T> snapshotsData) where T : struct
		{
			return 0;
		}

		public static void GetSnapshotByTickIndex<T>(TimelineSnapshotsData<T> snapshotsData, long tickIndex, TimelineDelegates.Interpolation<T> interpolation, out T result) where T : struct
		{
			result = default(T);
		}

		public static void GetSnapshotByTs<T>(TimelineSnapshotsData<T> snapshotsData, long ts, TimelineDelegates.Interpolation<T> interpolation, out T result) where T : struct
		{
			result = default(T);
		}

		private static void FindPointersForInterpolationByTickIndex<T>(TimelineSnapshotsData<T> snapshotsData, long tickIndex, out int sourcePointer, out int targetPointer) where T : struct
		{
			sourcePointer = default(int);
			targetPointer = default(int);
		}

		private static void FindPointersForInterpolationByTs<T>(TimelineSnapshotsData<T> snapshotsData, long ts, out int sourcePointer, out int targetPointer) where T : struct
		{
			sourcePointer = default(int);
			targetPointer = default(int);
		}

		public static void Add<T>(TimelineSnapshotsData<T> snapshotsData, long tickIndex, long stateTs, bool isWarped, [In][IsReadOnly] ref T data) where T : struct
		{
		}

		public static void ClearOld<T>(TimelineSnapshotsData<T> snapshotsData, long oldestPossibleTickIndex) where T : struct
		{
		}

		private static void AssertEmpty<T>(TimelineSnapshotsData<T> snapshotsData, long data) where T : struct
		{
		}

		private static void AssertTickIndexOutOfRange<T>(TimelineSnapshotsData<T> snapshotsData, long tickIndex) where T : struct
		{
		}

		private static void AssertTsOutOfRange<T>(TimelineSnapshotsData<T> snapshotsData, long ts) where T : struct
		{
		}

		private static void AssertInterpolationTime(float t)
		{
		}

		private static void AssertWrongTicksOrder<T>(TimelineSnapshotsData<T> snapshotsData, long tickIndex) where T : struct
		{
		}

		private static void AssertWrongTsOrder<T>(TimelineSnapshotsData<T> snapshotsData, long ts) where T : struct
		{
		}
	}
}

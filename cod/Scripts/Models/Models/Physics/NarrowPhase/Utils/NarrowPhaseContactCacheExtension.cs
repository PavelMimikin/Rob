using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Collections.Data;

namespace Models.Physics.NarrowPhase.Utils
{
	public static class NarrowPhaseContactCacheExtension
	{
		private const int NullFeatureCode = -1;

		public static readonly NarrowPhaseContactCache Null;

		private static NarrowPhaseContactCache _mock;

		public static ref NarrowPhaseContactCache Mock
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				throw null;
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddNull([In][IsReadOnly] ref PhysicsListData<NarrowPhaseContactCache> contactCaches)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Clear(ref NarrowPhaseContactCache cache)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsNull([In][IsReadOnly] ref NarrowPhaseContactCache cache)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsNull([In][IsReadOnly] ref NarrowPhaseContactCacheNative cache)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CastToNative([In][IsReadOnly] ref NarrowPhaseContactCache cache, out NarrowPhaseContactCacheNative cacheNative)
		{
			cacheNative = default(NarrowPhaseContactCacheNative);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CastFromNative([In][IsReadOnly] ref NarrowPhaseContactCacheNative cacheNative, out NarrowPhaseContactCache cache)
		{
			cache = default(NarrowPhaseContactCache);
		}
	}
}

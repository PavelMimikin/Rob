using System.Runtime.CompilerServices;
using Models.Physics.Collections.Data;

namespace Models.Physics.NarrowPhase.Utils;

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
	public static int AddNull(in PhysicsListData<NarrowPhaseContactCache> contactCaches)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Clear(ref NarrowPhaseContactCache cache)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsNull(in NarrowPhaseContactCache cache)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsNull(in NarrowPhaseContactCacheNative cache)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CastToNative(in NarrowPhaseContactCache cache, out NarrowPhaseContactCacheNative cacheNative)
	{
		cacheNative = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CastFromNative(in NarrowPhaseContactCacheNative cacheNative, out NarrowPhaseContactCache cache)
	{
		cache = default;
	}
}

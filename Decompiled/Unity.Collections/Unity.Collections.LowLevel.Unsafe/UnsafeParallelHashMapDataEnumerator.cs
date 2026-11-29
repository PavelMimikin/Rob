using System;
using System.Runtime.CompilerServices;

namespace Unity.Collections.LowLevel.Unsafe;

internal struct UnsafeParallelHashMapDataEnumerator
{
	[NativeDisableUnsafePtrRestriction]
	internal unsafe UnsafeParallelHashMapData* m_Buffer = null;

	internal int m_Index = 0;

	internal int m_BucketIndex = 0;

	internal int m_NextIndex = 0;

	internal unsafe UnsafeParallelHashMapDataEnumerator(UnsafeParallelHashMapData* data)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal bool MoveNext()
	{
		return false;
	}

	internal void Reset()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal KeyValue<TKey, TValue> GetCurrent<TKey, TValue>() where TKey : struct, IEquatable<TKey> where TValue : struct
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal TKey GetCurrentKey<TKey>() where TKey : struct, IEquatable<TKey>
	{
		return default;
	}
}

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Unity.Collections.LowLevel.Unsafe;

[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
internal struct HashMapHelper<TKey> where TKey : struct, IEquatable<TKey>
{
	internal struct Enumerator
	{
		[NativeDisableUnsafePtrRestriction]
		internal unsafe HashMapHelper<TKey>* m_Data = null;

		internal int m_Index = 0;

		internal int m_BucketIndex = 0;

		internal int m_NextIndex = 0;

		internal unsafe Enumerator(HashMapHelper<TKey>* data)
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
		internal KVPair<TKey, TValue> GetCurrent<TValue>() where TValue : struct
		{
			return default;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal TKey GetCurrentKey()
		{
			return default;
		}
	}

	[NativeDisableUnsafePtrRestriction]
	internal unsafe byte* Ptr;

	[NativeDisableUnsafePtrRestriction]
	internal unsafe TKey* Keys;

	[NativeDisableUnsafePtrRestriction]
	internal unsafe int* Next;

	[NativeDisableUnsafePtrRestriction]
	internal unsafe int* Buckets;

	internal int Count;

	internal int Capacity;

	internal int Log2MinGrowth;

	internal int BucketCapacity;

	internal int AllocatedIndex;

	internal int FirstFreeIdx;

	internal int SizeOfTValue;

	internal AllocatorManager.AllocatorHandle Allocator;

	internal const int kMinCapacity = 256;

	internal const int kMaxCapacity = 536870912;

	internal readonly bool IsCreated
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return false;
		}
	}

	internal readonly bool IsEmpty
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal int CalcCapacityCeilPow2(int capacity)
	{
		return 0;
	}

	internal static int GetBucketSize(int capacity)
	{
		return 0;
	}

	internal void Clear()
	{
	}

	internal void Init(int capacity, int sizeOfValueT, int minGrowth, AllocatorManager.AllocatorHandle allocator)
	{
	}

	internal void Dispose()
	{
	}

	internal unsafe static HashMapHelper<TKey>* Alloc(int capacity, int sizeOfValueT, int minGrowth, AllocatorManager.AllocatorHandle allocator)
	{
		return null;
	}

	internal unsafe static void Free(HashMapHelper<TKey>* data)
	{
	}

	internal void Resize(int newCapacity)
	{
	}

	internal void ResizeExact(int newCapacity, int newBucketCapacity)
	{
	}

	internal void TrimExcess()
	{
	}

	internal static long CalculateDataSize(int capacity, int bucketCapacity, int sizeOfTValue, out long outKeyOffset, out long outNextOffset, out long outBucketOffset)
	{
		outKeyOffset = default;
		outNextOffset = default;
		outBucketOffset = default;
		return 0L;
	}

	internal readonly int GetCount()
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private int GetBucket(in TKey key)
	{
		return 0;
	}

	internal int TryAdd(in TKey key)
	{
		return 0;
	}

	internal int Find(TKey key)
	{
		return 0;
	}

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
	internal bool TryGetValue<TValue>(TKey key, out TValue item) where TValue : struct
	{
		item = default;
		return false;
	}

	internal int TryRemove(TKey key)
	{
		return 0;
	}

	internal bool MoveNextSearch(ref int bucketIndex, ref int nextIndex, out int index)
	{
		index = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal bool MoveNext(ref int bucketIndex, ref int nextIndex, out int index)
	{
		index = default;
		return false;
	}

	internal NativeArray<TKey> GetKeyArray(AllocatorManager.AllocatorHandle allocator)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
	internal NativeArray<TValue> GetValueArray<TValue>(AllocatorManager.AllocatorHandle allocator) where TValue : struct
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
	internal NativeKeyValueArrays<TKey, TValue> GetKeyValueArrays<TValue>(AllocatorManager.AllocatorHandle allocator) where TValue : struct
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckIndexOutOfBounds(int idx)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckCapacity(int capacity)
	{
	}
}

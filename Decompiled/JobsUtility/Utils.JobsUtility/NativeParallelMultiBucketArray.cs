using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Utils.JobsUtility.ParallelWritersArrays;

namespace Utils.JobsUtility;

public struct NativeParallelMultiBucketArray<T> : IDisposable where T : struct
{
	public struct ParallelWriter : IDisposable
	{
		private UnsafeList<NativeList<T>.ParallelWriter> _parallelWriters = default;

		public int Count => 0;

		public ParallelWriter(NativeParallelMultiBucketArray<T> nativeParallelMultiBucketArray, int bucketsCount, Allocator allocator)
		{
		}

		public ParallelWriterArray1<T> GetParallelWritersArray1()
		{
			return default;
		}

		public ParallelWriterArray2<T> GetParallelWritersArray2()
		{
			return default;
		}

		public ParallelWriterArray3<T> GetParallelWritersArray3()
		{
			return default;
		}

		public ParallelWriterArray4<T> GetParallelWritersArray4()
		{
			return default;
		}

		public ParallelWriterArray5<T> GetParallelWritersArray5()
		{
			return default;
		}

		public readonly void AddNoResize(int id, T element)
		{
		}

		public void Dispose()
		{
		}

		public void Dispose(JobHandle jobHandle)
		{
		}
	}

	public struct ReadOnly(NativeParallelMultiBucketArray<T> nativeParallelMultiBucketArray, int bucketsCount, Allocator allocator) : IDisposable
	{
		private UnsafeList<ReadOnly<T>> _readOnlyList = default;

		public readonly ReadOnly<T> Get(int id)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}

		public void Dispose()
		{
		}
	}

	private struct Bucket : IDisposable
	{
		public NativeList<T> Data = default;

		public int Capacity => 0;

		public int Count => 0;

		public Bucket(int capacity, Allocator allocator)
		{
		}

		public NativeList<T>.ParallelWriter GetParallelWriter()
		{
			return default;
		}

		public ReadOnly<T> GetReadOnly()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}

		public void SetCapacity(int capacity)
		{
		}

		public void Clear()
		{
		}

		public void Dispose()
		{
		}

		public void Dispose(JobHandle jobHandle)
		{
		}
	}

	private readonly int _bucketsCount = 0;

	private UnsafeList<Bucket> _buckets = default;

	public readonly int BucketsCount => 0;

	public readonly int Capacity => 0;

	public NativeParallelMultiBucketArray(int bucketsCount, int bucketCapacity, Allocator allocator)
	{
	}

	public readonly ParallelWriter AsParallelWriter(Allocator allocator)
	{
		return default;
	}

	public readonly ReadOnly AsReadOnly(Allocator allocator)
	{
		return default;
	}

	public readonly NativeList<T> GetValues(int id)
	{
		return default;
	}

	public void Clear()
	{
	}

	public readonly int GetCount(int id)
	{
		return 0;
	}

	public readonly void SetCapacity(int capacity)
	{
	}

	public readonly int ElementsCountInAllBuckets()
	{
		return 0;
	}

	public void Dispose()
	{
	}

	public void Dispose(JobHandle jobHandle)
	{
	}
}

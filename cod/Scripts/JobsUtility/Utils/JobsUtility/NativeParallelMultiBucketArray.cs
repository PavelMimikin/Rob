using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Utils.JobsUtility.ParallelWritersArrays;

namespace Utils.JobsUtility
{
	public struct NativeParallelMultiBucketArray<T> : IDisposable where T : struct
	{
		public struct ParallelWriter : IDisposable
		{
			private UnsafeList<NativeList<T>.ParallelWriter> _parallelWriters;

			public int Count
			{
				get
				{
					return 0;
				}
			}

			public ParallelWriter(NativeParallelMultiBucketArray<T> nativeParallelMultiBucketArray, int bucketsCount, Allocator allocator)
			{
				_parallelWriters = default(UnsafeList<NativeList<T>.ParallelWriter>);
			}

			public ParallelWriterArray1<T> GetParallelWritersArray1()
			{
				return default(ParallelWriterArray1<T>);
			}

			public ParallelWriterArray2<T> GetParallelWritersArray2()
			{
				return default(ParallelWriterArray2<T>);
			}

			public ParallelWriterArray3<T> GetParallelWritersArray3()
			{
				return default(ParallelWriterArray3<T>);
			}

			public ParallelWriterArray4<T> GetParallelWritersArray4()
			{
				return default(ParallelWriterArray4<T>);
			}

			public ParallelWriterArray5<T> GetParallelWritersArray5()
			{
				return default(ParallelWriterArray5<T>);
			}

			[IsReadOnly]
			public void AddNoResize(int id, T element)
			{
			}

			public void Dispose()
			{
			}

			public void Dispose(JobHandle jobHandle)
			{
			}
		}

		public struct ReadOnly : IDisposable
		{
			private UnsafeList<ReadOnly<T>> _readOnlyList;

			public ReadOnly(NativeParallelMultiBucketArray<T> nativeParallelMultiBucketArray, int bucketsCount, Allocator allocator)
			{
				_readOnlyList = default(UnsafeList<ReadOnly<T>>);
			}

			[IsReadOnly]
			public ReadOnly<T> Get(int id)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnly<T>);
			}

			public void Dispose()
			{
			}
		}

		private struct Bucket : IDisposable
		{
			public NativeList<T> Data;

			public int Capacity
			{
				get
				{
					return 0;
				}
			}

			public int Count
			{
				get
				{
					return 0;
				}
			}

			public Bucket(int capacity, Allocator allocator)
			{
				Data = default(NativeList<T>);
			}

			public NativeList<T>.ParallelWriter GetParallelWriter()
			{
				return default(NativeList<T>.ParallelWriter);
			}

			public ReadOnly<T> GetReadOnly()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnly<T>);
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

		private readonly int _bucketsCount;

		private UnsafeList<Bucket> _buckets;

		public int BucketsCount
		{
			[IsReadOnly]
			get
			{
				return 0;
			}
		}

		public int Capacity
		{
			[IsReadOnly]
			get
			{
				return 0;
			}
		}

		public NativeParallelMultiBucketArray(int bucketsCount, int bucketCapacity, Allocator allocator)
		{
			_bucketsCount = 0;
			_buckets = default(UnsafeList<Bucket>);
		}

		[IsReadOnly]
		public ParallelWriter AsParallelWriter(Allocator allocator)
		{
			return default(ParallelWriter);
		}

		[IsReadOnly]
		public ReadOnly AsReadOnly(Allocator allocator)
		{
			return default(ReadOnly);
		}

		[IsReadOnly]
		public NativeList<T> GetValues(int id)
		{
			return default(NativeList<T>);
		}

		public void Clear()
		{
		}

		[IsReadOnly]
		public int GetCount(int id)
		{
			return 0;
		}

		[IsReadOnly]
		public void SetCapacity(int capacity)
		{
		}

		[IsReadOnly]
		public int ElementsCountInAllBuckets()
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
}

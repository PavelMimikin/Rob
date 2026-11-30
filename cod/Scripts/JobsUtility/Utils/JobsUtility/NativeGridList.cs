using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Mathematics;

namespace Utils.JobsUtility
{
	public struct NativeGridList<T> : IDisposable where T : struct
	{
		public struct ParallelWriter : IDisposable
		{
			private NativeParallelMultiBucketArray<T>.ParallelWriter _bucketArray;

			private readonly float2 _rectPosition;

			private readonly float2 _rectSize;

			private readonly int2 _gridSize;

			public ParallelWriter(NativeGridList<T> nativeGridList, Allocator allocator)
			{
				_bucketArray = default(NativeParallelMultiBucketArray<T>.ParallelWriter);
				_rectPosition = default(float2);
				_rectSize = default(float2);
				_gridSize = default(int2);
			}

			[IsReadOnly]
			public void AddNoResize(float2 position, T element)
			{
			}

			public void Dispose()
			{
			}
		}

		private readonly float2 _rectPosition;

		private readonly float2 _rectSize;

		private readonly int2 _gridSize;

		private NativeParallelMultiBucketArray<T> _bucketArray;

		public int Count
		{
			[IsReadOnly]
			get
			{
				return 0;
			}
		}

		public NativeGridList(float2 rectPosition, float2 rectSize, int2 gridSize, int cellCapacity, Allocator allocator)
		{
			_rectPosition = default(float2);
			_rectSize = default(float2);
			_gridSize = default(int2);
			_bucketArray = default(NativeParallelMultiBucketArray<T>);
		}

		[IsReadOnly]
		public void Add(float2 position, T element)
		{
		}

		[IsReadOnly]
		public NativeList<T> GetValues(int cellIndex)
		{
			return default(NativeList<T>);
		}

		private static int GetCellIndex(float2 position, float2 rectPosition, float2 rectSize, int2 gridSize)
		{
			return 0;
		}

		[IsReadOnly]
		public ParallelWriter AsParallelWriter(Allocator allocator)
		{
			return default(ParallelWriter);
		}

		public void Dispose()
		{
		}
	}
}

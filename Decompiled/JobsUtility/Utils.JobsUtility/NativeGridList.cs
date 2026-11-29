using System;
using Unity.Collections;
using Unity.Mathematics;

namespace Utils.JobsUtility;

public struct NativeGridList<T> : IDisposable where T : struct
{
	public struct ParallelWriter(NativeGridList<T> nativeGridList, Allocator allocator) : IDisposable
	{
		private NativeParallelMultiBucketArray<T>.ParallelWriter _bucketArray = default;

		private readonly float2 _rectPosition = default;

		private readonly float2 _rectSize = default;

		private readonly int2 _gridSize = default;

		public readonly void AddNoResize(float2 position, T element)
		{
		}

		public void Dispose()
		{
		}
	}

	private readonly float2 _rectPosition = default;

	private readonly float2 _rectSize = default;

	private readonly int2 _gridSize = default;

	private NativeParallelMultiBucketArray<T> _bucketArray = default;

	public readonly int Count => 0;

	public NativeGridList(float2 rectPosition, float2 rectSize, int2 gridSize, int cellCapacity, Allocator allocator)
	{
	}

	public readonly void Add(float2 position, T element)
	{
	}

	public readonly NativeList<T> GetValues(int cellIndex)
	{
		return default;
	}

	private static int GetCellIndex(float2 position, float2 rectPosition, float2 rectSize, int2 gridSize)
	{
		return 0;
	}

	public readonly ParallelWriter AsParallelWriter(Allocator allocator)
	{
		return default;
	}

	public void Dispose()
	{
	}
}

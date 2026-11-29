using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Jobs;

namespace Unity.Collections.LowLevel.Unsafe;

[GenerateTestsForBurstCompatibility]
public struct UnsafeAppendBuffer : INativeDisposable, IDisposable
{
	[GenerateTestsForBurstCompatibility]
	public struct Reader
	{
		public unsafe readonly byte* Ptr = null;

		public readonly int Size = 0;

		public int Offset = 0;

		public bool EndOfBuffer => false;

		public unsafe Reader(ref UnsafeAppendBuffer buffer)
		{
		}

		public unsafe Reader(void* ptr, int length)
		{
		}

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
		public void ReadNext<T>(out T value) where T : struct
		{
			value = default;
		}

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
		public T ReadNext<T>() where T : struct
		{
			return default;
		}

		public unsafe void* ReadNext(int structSize)
		{
			return null;
		}

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
		public void ReadNext<T>(out NativeArray<T> value, AllocatorManager.AllocatorHandle allocator) where T : struct
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			value = default;
		}

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
		public unsafe void* ReadNextArray<T>(out int length) where T : struct
		{
			length = default;
			return null;
		}

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void CheckBounds(int structSize)
		{
		}
	}

	[NativeDisableUnsafePtrRestriction]
	public unsafe byte* Ptr = null;

	public int Length = 0;

	public int Capacity = 0;

	public AllocatorManager.AllocatorHandle Allocator = default;

	public readonly int Alignment = 0;

	public readonly bool IsEmpty
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return false;
		}
	}

	public readonly bool IsCreated
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return false;
		}
	}

	public unsafe UnsafeAppendBuffer(int initialCapacity, int alignment, AllocatorManager.AllocatorHandle allocator)
	{
	}

	public unsafe UnsafeAppendBuffer(void* ptr, int length)
	{
	}

	public void Dispose()
	{
	}

	public JobHandle Dispose(JobHandle inputDeps)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public void Reset()
	{
	}

	public void SetCapacity(int capacity)
	{
	}

	public void ResizeUninitialized(int length)
	{
	}

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
	public void Add<T>(T value) where T : struct
	{
	}

	public unsafe void Add(void* ptr, int structSize)
	{
	}

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
	public unsafe void AddArray<T>(void* ptr, int length) where T : struct
	{
	}

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
	public void Add<T>(NativeArray<T> value) where T : struct
	{
	}

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
	public T Pop<T>() where T : struct
	{
		return default;
	}

	public unsafe void Pop(void* ptr, int structSize)
	{
	}

	public Reader AsReader()
	{
		return default;
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckAlignment(int alignment)
	{
	}
}

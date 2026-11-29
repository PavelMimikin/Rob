using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Jobs;

namespace Unity.Collections.LowLevel.Unsafe;

[GenerateTestsForBurstCompatibility]
public struct UnsafeStream(int bufferCount, AllocatorManager.AllocatorHandle allocator) : INativeDisposable, IDisposable
{
	[BurstCompile]
	private struct DisposeJob : IJob
	{
		public UnsafeStream Container;

		public void Execute()
		{
		}
	}

	[BurstCompile]
	private struct ConstructJobList : IJob
	{
		public UnsafeStream Container;

		[ReadOnly]
		[NativeDisableUnsafePtrRestriction]
		public unsafe UntypedUnsafeList* List;

		public void Execute()
		{
		}
	}

	[BurstCompile]
	private struct ConstructJob : IJob
	{
		public UnsafeStream Container;

		[ReadOnly]
		public NativeArray<int> Length;

		public void Execute()
		{
		}
	}

	[GenerateTestsForBurstCompatibility]
	public struct Writer
	{
		[NativeDisableUnsafePtrRestriction]
		internal AllocatorManager.Block m_BlockData = default;

		[NativeDisableUnsafePtrRestriction]
		private unsafe UnsafeStreamBlock* m_CurrentBlock = null;

		[NativeDisableUnsafePtrRestriction]
		private unsafe byte* m_CurrentPtr = null;

		[NativeDisableUnsafePtrRestriction]
		private unsafe byte* m_CurrentBlockEnd = null;

		internal int m_ForeachIndex = 0;

		private int m_ElementCount = 0;

		[NativeDisableUnsafePtrRestriction]
		private unsafe UnsafeStreamBlock* m_FirstBlock = null;

		private int m_FirstOffset = 0;

		private int m_NumberOfBlocks = 0;

		[NativeSetThreadIndex]
		private int m_ThreadIndex = 0;

		public int ForEachCount => 0;

		internal unsafe Writer(ref UnsafeStream stream)
		{
		}

		public void BeginForEachIndex(int foreachIndex)
		{
		}

		public void EndForEachIndex()
		{
		}

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
		public void Write<T>(T value) where T : struct
		{
		}

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
		public ref T Allocate<T>() where T : struct
		{
			throw null;
		}

		public unsafe byte* Allocate(int size)
		{
			return null;
		}
	}

	[GenerateTestsForBurstCompatibility]
	public struct Reader
	{
		[NativeDisableUnsafePtrRestriction]
		internal AllocatorManager.Block m_BlockData = default;

		[NativeDisableUnsafePtrRestriction]
		internal unsafe UnsafeStreamBlock* m_CurrentBlock = null;

		[NativeDisableUnsafePtrRestriction]
		internal unsafe byte* m_CurrentPtr = null;

		[NativeDisableUnsafePtrRestriction]
		internal unsafe byte* m_CurrentBlockEnd = null;

		internal int m_RemainingItemCount = 0;

		internal int m_LastBlockSize = 0;

		public int ForEachCount => 0;

		public int RemainingItemCount => 0;

		internal unsafe Reader(ref UnsafeStream stream)
		{
		}

		public int BeginForEachIndex(int foreachIndex)
		{
			return 0;
		}

		public void EndForEachIndex()
		{
		}

		public unsafe byte* ReadUnsafePtr(int size)
		{
			return null;
		}

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
		public ref T Read<T>() where T : struct
		{
			throw null;
		}

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
		public ref T Peek<T>() where T : struct
		{
			throw null;
		}

		public int Count()
		{
			return 0;
		}
	}

	[NativeDisableUnsafePtrRestriction]
	internal AllocatorManager.Block m_BlockData = default;

	public readonly bool IsCreated
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return false;
		}
	}

	public readonly int ForEachCount => 0;

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
	public static JobHandle ScheduleConstruct<T>(out UnsafeStream stream, NativeList<T> bufferCount, JobHandle dependency, AllocatorManager.AllocatorHandle allocator) where T : struct
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		stream = default;
		return default;
	}

	public static JobHandle ScheduleConstruct(out UnsafeStream stream, NativeArray<int> bufferCount, JobHandle dependency, AllocatorManager.AllocatorHandle allocator)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		stream = default;
		return default;
	}

	internal static void AllocateBlock(out UnsafeStream stream, AllocatorManager.AllocatorHandle allocator)
	{
		stream = default;
	}

	internal void AllocateForEach(int forEachCount)
	{
	}

	public readonly bool IsEmpty()
	{
		return false;
	}

	public Reader AsReader()
	{
		return default;
	}

	public Writer AsWriter()
	{
		return default;
	}

	public int Count()
	{
		return 0;
	}

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
	public NativeArray<T> ToNativeArray<T>(AllocatorManager.AllocatorHandle allocator) where T : struct
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private void Deallocate()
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
}

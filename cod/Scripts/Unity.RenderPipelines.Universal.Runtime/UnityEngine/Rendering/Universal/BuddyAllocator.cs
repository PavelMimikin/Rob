using System;
using Unity.Collections;

namespace UnityEngine.Rendering.Universal
{
	internal struct BuddyAllocator : IDisposable
	{
		private struct Header
		{
			public int branchingOrder;

			public int levelCount;

			public int allocationCount;

			public int freeAllocationIdsCount;
		}

		private unsafe void* m_Data;

		private ValueTuple<int, int> m_ActiveFreeMaskCounts;

		private ValueTuple<int, int> m_FreeMasksStorage;

		private ValueTuple<int, int> m_FreeMaskIndicesStorage;

		private Allocator m_Allocator;

		private ref Header header
		{
			get
			{
				throw null;
			}
		}

		private NativeArray<int> freeMaskCounts
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(NativeArray<int>);
			}
		}

		private NativeArray<ulong> freeMasksStorage
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(NativeArray<ulong>);
			}
		}

		private NativeArray<int> freeMaskIndicesStorage
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(NativeArray<int>);
			}
		}

		public int levelCount
		{
			get
			{
				return 0;
			}
		}

		private NativeArray<ulong> FreeMasks(int level)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<ulong>);
		}

		private NativeArray<int> FreeMaskIndices(int level)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<int>);
		}

		public unsafe BuddyAllocator(int levelCount, int branchingOrder, Allocator allocator = (Allocator)4)
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			m_Data = null;
			m_ActiveFreeMaskCounts = default(ValueTuple<int, int>);
			m_FreeMasksStorage = default(ValueTuple<int, int>);
			m_FreeMaskIndicesStorage = default(ValueTuple<int, int>);
			m_Allocator = (Allocator)0;
		}

		public bool TryAllocate(int requestedLevel, out BuddyAllocation allocation)
		{
			allocation = default(BuddyAllocation);
			return false;
		}

		public void Free(BuddyAllocation allocation)
		{
		}

		public void Dispose()
		{
		}

		private NativeArray<T> GetNativeArray<T>(int offset, int length) where T : struct
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<T>);
		}

		private static int LevelOffset(int level, int branchingOrder)
		{
			return 0;
		}

		private static int LevelLength(int level, int branchingOrder)
		{
			return 0;
		}

		private static int LevelOffset64(int level, int branchingOrder)
		{
			return 0;
		}

		private static int LevelLength64(int level, int branchingOrder)
		{
			return 0;
		}

		private static ValueTuple<int, int> AllocateRange<T>(int length, ref int dataSize) where T : struct
		{
			return default(ValueTuple<int, int>);
		}

		private static int AlignForward(int offset, int alignment)
		{
			return 0;
		}

		private unsafe static void* PtrAdd(void* ptr, int bytes)
		{
			return null;
		}

		private static int Pow2(int n)
		{
			return 0;
		}

		private static int Pow2N(int x, int n)
		{
			return 0;
		}
	}
}

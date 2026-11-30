using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Jobs;

namespace Unity.Collections.LowLevel.Unsafe
{
	[DebuggerDisplay("Length = {Length}, IsCreated = {IsCreated}")]
	[DebuggerTypeProxy(typeof(UnsafeBitArrayDebugView))]
	[GenerateTestsForBurstCompatibility]
	public struct UnsafeBitArray : INativeDisposable, IDisposable
	{
		public struct ReadOnly
		{
			[NativeDisableUnsafePtrRestriction]
			public unsafe readonly ulong* Ptr;

			public readonly int Length;

			public bool IsCreated
			{
				[IsReadOnly]
				get
				{
					return false;
				}
			}

			public bool IsEmpty
			{
				[IsReadOnly]
				get
				{
					return false;
				}
			}

			internal unsafe ReadOnly(ulong* ptr, int length)
			{
				Ptr = null;
				Length = 0;
			}

			[IsReadOnly]
			public ulong GetBits(int pos, int numBits = 1)
			{
				return 0uL;
			}

			[IsReadOnly]
			public bool IsSet(int pos)
			{
				return false;
			}

			[IsReadOnly]
			public int Find(int pos, int numBits)
			{
				return 0;
			}

			[IsReadOnly]
			public int Find(int pos, int count, int numBits)
			{
				return 0;
			}

			[IsReadOnly]
			public bool TestNone(int pos, int numBits = 1)
			{
				return false;
			}

			[IsReadOnly]
			public bool TestAny(int pos, int numBits = 1)
			{
				return false;
			}

			[IsReadOnly]
			public bool TestAll(int pos, int numBits = 1)
			{
				return false;
			}

			[IsReadOnly]
			public int CountBits(int pos, int numBits = 1)
			{
				return 0;
			}

			[IsReadOnly]
			[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
			[Conditional("UNITY_DOTS_DEBUG")]
			private void CheckArgs(int pos, int numBits)
			{
			}

			[IsReadOnly]
			[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
			[Conditional("UNITY_DOTS_DEBUG")]
			private void CheckArgsPosCount(int begin, int count, int numBits)
			{
			}

			[IsReadOnly]
			[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
			[Conditional("UNITY_DOTS_DEBUG")]
			private void CheckArgsUlong(int pos, int numBits)
			{
			}
		}

		[NativeDisableUnsafePtrRestriction]
		public unsafe ulong* Ptr;

		public int Length;

		public int Capacity;

		public AllocatorManager.AllocatorHandle Allocator;

		public const int MaxCapacity = 2147483584;

		public bool IsCreated
		{
			[IsReadOnly]
			get
			{
				return false;
			}
		}

		public bool IsEmpty
		{
			[IsReadOnly]
			get
			{
				return false;
			}
		}

		public unsafe UnsafeBitArray(void* ptr, int sizeInBytes, AllocatorManager.AllocatorHandle allocator = default(AllocatorManager.AllocatorHandle))
		{
			Ptr = null;
			Length = 0;
			Capacity = 0;
			Allocator = default(AllocatorManager.AllocatorHandle);
		}

		public unsafe UnsafeBitArray(int numBits, AllocatorManager.AllocatorHandle allocator, NativeArrayOptions options = (NativeArrayOptions)1)
		{
			Ptr = null;
			Length = 0;
			Capacity = 0;
			Allocator = default(AllocatorManager.AllocatorHandle);
		}

		internal unsafe static UnsafeBitArray* Alloc(AllocatorManager.AllocatorHandle allocator)
		{
			return null;
		}

		internal unsafe static void Free(UnsafeBitArray* data, AllocatorManager.AllocatorHandle allocator)
		{
		}

		private void Realloc(int capacityInBits)
		{
		}

		public void Resize(int numBits, NativeArrayOptions options = (NativeArrayOptions)0)
		{
		}

		public void SetCapacity(int capacityInBits)
		{
		}

		public void TrimExcess()
		{
		}

		public void Dispose()
		{
		}

		public JobHandle Dispose(JobHandle inputDeps)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		public void Clear()
		{
		}

		public unsafe static void Set(ulong* ptr, int pos, bool value)
		{
		}

		public void Set(int pos, bool value)
		{
		}

		public void SetBits(int pos, bool value, int numBits)
		{
		}

		public void SetBits(int pos, ulong value, int numBits = 1)
		{
		}

		public ulong GetBits(int pos, int numBits = 1)
		{
			return 0uL;
		}

		public bool IsSet(int pos)
		{
			return false;
		}

		internal void CopyUlong(int dstPos, ref UnsafeBitArray srcBitArray, int srcPos, int numBits)
		{
		}

		public void Copy(int dstPos, int srcPos, int numBits)
		{
		}

		public void Copy(int dstPos, ref UnsafeBitArray srcBitArray, int srcPos, int numBits)
		{
		}

		public int Find(int pos, int numBits)
		{
			return 0;
		}

		public int Find(int pos, int count, int numBits)
		{
			return 0;
		}

		public bool TestNone(int pos, int numBits = 1)
		{
			return false;
		}

		public bool TestAny(int pos, int numBits = 1)
		{
			return false;
		}

		public bool TestAll(int pos, int numBits = 1)
		{
			return false;
		}

		public int CountBits(int pos, int numBits = 1)
		{
			return 0;
		}

		public ReadOnly AsReadOnly()
		{
			return default(ReadOnly);
		}

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private static void CheckSizeMultipleOf8(int sizeInBytes)
		{
		}

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void CheckArgs(int pos, int numBits)
		{
		}

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void CheckArgsPosCount(int begin, int count, int numBits)
		{
		}

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void CheckArgsUlong(int pos, int numBits)
		{
		}

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private static void CheckArgsCopy(ref UnsafeBitArray dstBitArray, int dstPos, ref UnsafeBitArray srcBitArray, int srcPos, int numBits)
		{
		}
	}
}

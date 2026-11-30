using Unity.Collections;
using Unity.Jobs;

namespace UnityEngine.Rendering
{
	internal struct ParallelBitArray
	{
		private Allocator m_Allocator;

		private NativeArray<long> m_Bits;

		private int m_Length;

		public int Length
		{
			get
			{
				return 0;
			}
		}

		public bool IsCreated
		{
			get
			{
				return false;
			}
		}

		public ParallelBitArray(int length, Allocator allocator, NativeArrayOptions options = (NativeArrayOptions)1)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			m_Allocator = (Allocator)0;
			m_Bits = default(NativeArray<long>);
			m_Length = 0;
		}

		public void Dispose()
		{
		}

		public void Dispose(JobHandle inputDeps)
		{
		}

		public void Resize(int newLength)
		{
		}

		public void Set(int index, bool value)
		{
		}

		public bool Get(int index)
		{
			return false;
		}

		public ulong GetChunk(int chunk_index)
		{
			return 0uL;
		}

		public void SetChunk(int chunk_index, ulong chunk_bits)
		{
		}

		public ulong InterlockedReadChunk(int chunk_index)
		{
			return 0uL;
		}

		public void InterlockedOrChunk(int chunk_index, ulong chunk_bits)
		{
		}

		public int ChunkCount()
		{
			return 0;
		}

		public ParallelBitArray GetSubArray(int length)
		{
			return default(ParallelBitArray);
		}

		public NativeArray<long> GetBitsArray()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<long>);
		}

		public void FillZeroes(int length)
		{
		}
	}
}

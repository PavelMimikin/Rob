using Unity.Collections;
using Unity.Jobs;

namespace UnityEngine.Rendering;

internal struct ParallelBitArray
{
	private Allocator m_Allocator = (Allocator)0;

	private NativeArray<long> m_Bits = default;

	private int m_Length = 0;

	public int Length => 0;

	public bool IsCreated => false;

	public ParallelBitArray(int length, Allocator allocator, NativeArrayOptions options = (NativeArrayOptions)1)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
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
		return default;
	}

	public NativeArray<long> GetBitsArray()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public void FillZeroes(int length)
	{
	}
}

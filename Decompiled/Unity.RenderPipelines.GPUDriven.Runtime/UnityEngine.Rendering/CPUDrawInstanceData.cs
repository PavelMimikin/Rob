using Unity.Collections;

namespace UnityEngine.Rendering;

internal class CPUDrawInstanceData
{
	private NativeParallelHashMap<RangeKey, int> m_RangeHash;

	private NativeList<DrawRange> m_DrawRanges;

	private NativeParallelHashMap<DrawKey, int> m_BatchHash;

	private NativeList<DrawBatch> m_DrawBatches;

	private NativeList<DrawInstance> m_DrawInstances;

	private NativeList<int> m_DrawInstanceIndices;

	private NativeList<int> m_DrawBatchIndices;

	private bool m_NeedsRebuild;

	public NativeList<DrawInstance> drawInstances => default;

	public NativeParallelHashMap<DrawKey, int> batchHash => default;

	public NativeList<DrawBatch> drawBatches => default;

	public NativeParallelHashMap<RangeKey, int> rangeHash => default;

	public NativeList<DrawRange> drawRanges => default;

	public NativeArray<int> drawBatchIndices
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public NativeArray<int> drawInstanceIndices
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public bool valid => false;

	public void Initialize()
	{
	}

	public void Dispose()
	{
	}

	public void RebuildDrawListsIfNeeded()
	{
	}

	public void DestroyDrawInstanceIndices(NativeArray<int> drawInstanceIndicesToDestroy)
	{
	}

	public void DestroyDrawInstances(NativeArray<InstanceHandle> destroyedInstances)
	{
	}

	public void DestroyMaterialDrawInstances(NativeArray<uint> destroyedBatchMaterials)
	{
	}

	public void NeedsRebuild()
	{
	}
}

using System;
using Unity.Collections;
using Unity.Jobs;

namespace UnityEngine.Rendering;

internal class InstanceCullingBatcher : IDisposable
{
	private RenderersBatchersContext m_BatchersContext;

	private CPUDrawInstanceData m_DrawInstanceData;

	private BatchRendererGroup m_BRG;

	private NativeParallelHashMap<uint, BatchID> m_GlobalBatchIDs;

	private InstanceCuller m_Culler;

	private NativeParallelHashMap<EntityId, BatchMaterialID> m_BatchMaterialHash;

	private NativeParallelHashMap<EntityId, GPUDrivenPackedMaterialData> m_PackedMaterialHash;

	private NativeParallelHashMap<EntityId, BatchMeshID> m_BatchMeshHash;

	private int m_CachedInstanceDataBufferLayoutVersion;

	private OnCullingCompleteCallback m_OnCompleteCallback;

	public NativeParallelHashMap<EntityId, BatchMaterialID> batchMaterialHash => default;

	public NativeParallelHashMap<EntityId, GPUDrivenPackedMaterialData> packedMaterialHash => default;

	internal ref InstanceCuller culler
	{
		get
		{
			throw null;
		}
	}

	public InstanceCullingBatcher(RenderersBatchersContext batcherContext, InstanceCullingBatcherDesc desc, OnFinishedCulling onFinishedCulling)
	{
	}

	public void Dispose()
	{
	}

	private BatchID GetBatchID(InstanceComponentGroup componentsOverriden)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private void UpdateInstanceDataBufferLayoutVersion()
	{
	}

	public CPUDrawInstanceData GetDrawInstanceData()
	{
		return null;
	}

	public JobHandle OnPerformCulling(BatchRendererGroup rendererGroup, BatchCullingContext cc, BatchCullingOutput cullingOutput, IntPtr userContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public void OnFinishedCulling(IntPtr customCullingResult)
	{
	}

	public void DestroyDrawInstances(NativeArray<InstanceHandle> instances)
	{
	}

	public void DestroyMaterials(NativeArray<EntityId> destroyedMaterials)
	{
	}

	public void DestroyMeshes(NativeArray<EntityId> destroyedMeshes)
	{
	}

	public void PostCullBeginCameraRendering(RenderRequestBatcherContext context)
	{
	}

	private void RegisterBatchMeshes(NativeArray<EntityId> meshIDs)
	{
	}

	private void RegisterBatchMaterials(in NativeArray<EntityId> usedMaterialIDs, in NativeArray<GPUDrivenPackedMaterialData> usedPackedMaterialDatas)
	{
	}

	public JobHandle SchedulePackedMaterialCacheUpdate(NativeArray<EntityId> materialIDs, NativeArray<GPUDrivenPackedMaterialData> packedMaterialDatas)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public void BuildBatch(NativeArray<InstanceHandle> instances, in GPUDrivenRendererGroupData rendererData, bool registerMaterialsAndMeshes)
	{
	}

	public void InstanceOccludersUpdated(int viewInstanceID, int subviewMask)
	{
	}

	public void UpdateFrame()
	{
	}

	public ParallelBitArray GetCompactedVisibilityMasks(bool syncCullingJobs)
	{
		return default;
	}

	public void OnEndContextRendering()
	{
	}

	public void OnBeginCameraRendering(Camera camera)
	{
	}

	public void OnEndCameraRendering(Camera camera)
	{
	}
}

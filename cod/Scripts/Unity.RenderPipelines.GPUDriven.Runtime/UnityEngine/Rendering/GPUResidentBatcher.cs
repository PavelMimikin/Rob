using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering
{
	internal class GPUResidentBatcher : IDisposable
	{
		private ParallelBitArray m_ProcessedThisFrameTreeBits;

		private RenderersBatchersContext m_BatchersContext;

		private GPUDrivenProcessor m_GPUDrivenProcessor;

		private GPUDrivenRendererDataCallback m_UpdateRendererInstancesAndBatchesCallback;

		private GPUDrivenRendererDataCallback m_UpdateRendererBatchesCallback;

		private InstanceCullingBatcher m_InstanceCullingBatcher;

		internal RenderersBatchersContext batchersContext
		{
			get
			{
				return null;
			}
		}

		internal OcclusionCullingCommon occlusionCullingCommon
		{
			get
			{
				return null;
			}
		}

		internal InstanceCullingBatcher instanceCullingBatcher
		{
			get
			{
				return null;
			}
		}

		private void ProcessTrees()
		{
		}

		private void UpdateSpeedTreeWindAndUploadWindParamsToGPU(NativeArray<int> treeRendererIDs, NativeArray<InstanceHandle> treeInstances, bool history)
		{
		}

		public GPUResidentBatcher(RenderersBatchersContext batcherContext, InstanceCullingBatcherDesc instanceCullerBatcherDesc, GPUDrivenProcessor gpuDrivenProcessor)
		{
		}

		public void Dispose()
		{
		}

		public void OnBeginContextRendering()
		{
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

		public void UpdateFrame()
		{
		}

		public void DestroyMaterials(NativeArray<EntityId> destroyedMaterials)
		{
		}

		public void DestroyDrawInstances(NativeArray<InstanceHandle> instances)
		{
		}

		public void DestroyMeshes(NativeArray<EntityId> destroyedMeshes)
		{
		}

		internal void FreeRendererGroupInstances(NativeArray<EntityId> rendererGroupIDs)
		{
		}

		public void InstanceOcclusionTest(RenderGraph renderGraph, [In][IsReadOnly] ref OcclusionCullingSettings settings, ReadOnlySpan<SubviewOcclusionTest> subviewOcclusionTests)
		{
		}

		public void UpdateInstanceOccluders(RenderGraph renderGraph, [In][IsReadOnly] ref OccluderParameters occluderParams, ReadOnlySpan<OccluderSubviewUpdate> occluderSubviewUpdates)
		{
		}

		public void UpdateRenderers(NativeArray<EntityId> renderersID, bool materialUpdateOnly = false)
		{
		}

		public JobHandle SchedulePackedMaterialCacheUpdate(NativeArray<EntityId> materialIDs, NativeArray<GPUDrivenPackedMaterialData> packedMaterialDatas)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		public void PostCullBeginCameraRendering(RenderRequestBatcherContext context)
		{
		}

		public void OnSetupAmbientProbe()
		{
		}

		private void UpdateRendererInstancesAndBatches([In][IsReadOnly] ref GPUDrivenRendererGroupData rendererData, IList<Mesh> meshes, IList<Material> materials)
		{
		}

		private void UpdateRendererBatches([In][IsReadOnly] ref GPUDrivenRendererGroupData rendererData, IList<Mesh> meshes, IList<Material> materials)
		{
		}

		private void OnFinishedCulling(IntPtr customCullingResult)
		{
		}
	}
}

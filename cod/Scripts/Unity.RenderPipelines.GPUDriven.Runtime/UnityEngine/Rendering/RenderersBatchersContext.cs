using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Jobs;

namespace UnityEngine.Rendering
{
	internal class RenderersBatchersContext : IDisposable
	{
		private InstanceDataSystem m_InstanceDataSystem;

		private GPUResidentDrawerResources m_Resources;

		private GPUDrivenProcessor m_GPUDrivenProcessor;

		private LODGroupDataPool m_LODGroupDataPool;

		internal GPUInstanceDataBuffer m_InstanceDataBuffer;

		private RenderersParameters m_RenderersParameters;

		private GPUInstanceDataBufferUploader.GPUResources m_UploadResources;

		private GPUInstanceDataBufferGrower.GPUResources m_GrowerResources;

		internal CommandBuffer m_CmdBuffer;

		private SphericalHarmonicsL2 m_CachedAmbientProbe;

		private float m_SmallMeshScreenPercentage;

		private GPUDrivenLODGroupDataCallback m_UpdateLODGroupCallback;

		private GPUDrivenLODGroupDataCallback m_TransformLODGroupCallback;

		private OcclusionCullingCommon m_OcclusionCullingCommon;

		private DebugRendererBatcherStats m_DebugStats;

		public RenderersParameters renderersParameters
		{
			get
			{
				return default(RenderersParameters);
			}
		}

		public GraphicsBuffer gpuInstanceDataBuffer
		{
			get
			{
				return null;
			}
		}

		public int activeLodGroupCount
		{
			get
			{
				return 0;
			}
		}

		public ReadOnly<GPUInstanceComponentDesc> defaultDescriptions
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnly<GPUInstanceComponentDesc>);
			}
		}

		public NativeArray<MetadataValue> defaultMetadata
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(NativeArray<MetadataValue>);
			}
		}

		public NativeList<LODGroupCullingData> lodGroupCullingData
		{
			get
			{
				return default(NativeList<LODGroupCullingData>);
			}
		}

		public int instanceDataBufferVersion
		{
			get
			{
				return 0;
			}
		}

		public int instanceDataBufferLayoutVersion
		{
			get
			{
				return 0;
			}
		}

		public SphericalHarmonicsL2 cachedAmbientProbe
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(SphericalHarmonicsL2);
			}
		}

		public bool hasBoundingSpheres
		{
			get
			{
				return false;
			}
		}

		public int cameraCount
		{
			get
			{
				return 0;
			}
		}

		public CPUInstanceData.ReadOnly instanceData
		{
			get
			{
				return default(CPUInstanceData.ReadOnly);
			}
		}

		public CPUSharedInstanceData.ReadOnly sharedInstanceData
		{
			get
			{
				return default(CPUSharedInstanceData.ReadOnly);
			}
		}

		public CPUPerCameraInstanceData perCameraInstanceData
		{
			get
			{
				return default(CPUPerCameraInstanceData);
			}
		}

		public GPUInstanceDataBuffer.ReadOnly instanceDataBuffer
		{
			get
			{
				return default(GPUInstanceDataBuffer.ReadOnly);
			}
		}

		public NativeArray<InstanceHandle> aliveInstances
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(NativeArray<InstanceHandle>);
			}
		}

		public float smallMeshScreenPercentage
		{
			get
			{
				return 0f;
			}
		}

		public GPUResidentDrawerResources resources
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

		internal DebugRendererBatcherStats debugStats
		{
			get
			{
				return null;
			}
		}

		public RenderersBatchersContext([In][IsReadOnly] ref RenderersBatchersContextDesc desc, GPUDrivenProcessor gpuDrivenProcessor, GPUResidentDrawerResources resources)
		{
		}

		public void Dispose()
		{
		}

		public int GetMaxInstancesOfType(InstanceType instanceType)
		{
			return 0;
		}

		public int GetAliveInstancesOfType(InstanceType instanceType)
		{
			return 0;
		}

		public void GrowInstanceBuffer([In][IsReadOnly] ref InstanceNumInfo instanceNumInfo)
		{
		}

		private void EnsureInstanceBufferCapacity()
		{
		}

		private void UpdateLODGroupData([In][IsReadOnly] ref GPUDrivenLODGroupData lodGroupData)
		{
		}

		private void TransformLODGroupData([In][IsReadOnly] ref GPUDrivenLODGroupData lodGroupData)
		{
		}

		public void DestroyLODGroups(NativeArray<EntityId> destroyed)
		{
		}

		public void UpdateLODGroups(NativeArray<EntityId> changedID)
		{
		}

		public void ReallocateAndGetInstances([In][IsReadOnly] ref GPUDrivenRendererGroupData rendererData, NativeArray<InstanceHandle> instances)
		{
		}

		public JobHandle ScheduleUpdateInstanceDataJob(NativeArray<InstanceHandle> instances, [In][IsReadOnly] ref GPUDrivenRendererGroupData rendererData)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		public void FreeRendererGroupInstances(NativeArray<EntityId> rendererGroupsID)
		{
		}

		public void FreeInstances(NativeArray<InstanceHandle> instances)
		{
		}

		public JobHandle ScheduleQueryRendererGroupInstancesJob(NativeArray<EntityId> rendererGroupIDs, NativeArray<InstanceHandle> instances)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		public JobHandle ScheduleQueryRendererGroupInstancesJob(NativeArray<EntityId> rendererGroupIDs, NativeList<InstanceHandle> instances)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		public JobHandle ScheduleQueryRendererGroupInstancesJob(NativeArray<EntityId> rendererGroupIDs, NativeArray<int> instancesOffset, NativeArray<int> instancesCount, NativeList<InstanceHandle> instances)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		public JobHandle ScheduleQueryMeshInstancesJob(NativeArray<EntityId> sortedMeshIDs, NativeList<InstanceHandle> instances)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		public void ChangeInstanceBufferVersion()
		{
		}

		public GPUInstanceDataBufferUploader CreateDataBufferUploader(int capacity, InstanceType instanceType)
		{
			return default(GPUInstanceDataBufferUploader);
		}

		public void SubmitToGpu(NativeArray<InstanceHandle> instances, ref GPUInstanceDataBufferUploader uploader, bool submitOnlyWrittenParams)
		{
		}

		public void SubmitToGpu(NativeArray<GPUInstanceIndex> gpuInstanceIndices, ref GPUInstanceDataBufferUploader uploader, bool submitOnlyWrittenParams)
		{
		}

		public void InitializeInstanceTransforms(NativeArray<InstanceHandle> instances, NativeArray<Matrix4x4> localToWorldMatrices, NativeArray<Matrix4x4> prevLocalToWorldMatrices)
		{
		}

		public void UpdateInstanceTransforms(NativeArray<InstanceHandle> instances, NativeArray<Matrix4x4> localToWorldMatrices)
		{
		}

		public void UpdateAmbientProbeAndGpuBuffer(bool forceUpdate)
		{
		}

		public void UpdateInstanceWindDataHistory(NativeArray<GPUInstanceIndex> gpuInstanceIndices)
		{
		}

		public void UpdateInstanceMotions()
		{
		}

		public void TransformLODGroups(NativeArray<EntityId> lodGroupsID)
		{
		}

		public void UpdatePerFrameInstanceVisibility([In][IsReadOnly] ref ParallelBitArray compactedVisibilityMasks)
		{
		}

		public JobHandle ScheduleCollectInstancesLODGroupAndMasksJob(NativeArray<InstanceHandle> instances, NativeArray<uint> lodGroupAndMasks)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		public InstanceHandle GetRendererInstanceHandle(EntityId rendererID)
		{
			return default(InstanceHandle);
		}

		public void GetVisibleTreeInstances([In][IsReadOnly] ref ParallelBitArray compactedVisibilityMasks, [In][IsReadOnly] ref ParallelBitArray processedBits, NativeList<int> visibeTreeRendererIDs, NativeList<InstanceHandle> visibeTreeInstances, bool becomeVisibleOnly, out int becomeVisibeTreeInstancesCount)
		{
			becomeVisibeTreeInstancesCount = default(int);
		}

		public GPUInstanceDataBuffer GetInstanceDataBuffer()
		{
			return null;
		}

		public void UpdateFrame()
		{
		}

		public void FreePerCameraInstanceData(NativeArray<EntityId> cameraIDs)
		{
		}

		public void UpdateCameras(NativeArray<EntityId> cameraIDs)
		{
		}
	}
}

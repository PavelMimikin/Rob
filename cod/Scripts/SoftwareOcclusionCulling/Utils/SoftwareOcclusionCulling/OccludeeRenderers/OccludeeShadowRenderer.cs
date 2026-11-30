using System;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Utils.Geometry;
using Utils.SoftwareOcclusionCulling.Data;

namespace Utils.SoftwareOcclusionCulling.OccludeeRenderers
{
	public class OccludeeShadowRenderer : IDisposable
	{
		private readonly OccludeesStaticGeometry _occludeesStaticGeometry;

		private readonly OccludeeRendererDynamicObjects _occludeeRendererDynamicObjects;

		private readonly Transform _directionalLightTransform;

		private readonly Camera _shadowsCamera;

		private readonly Transform _shadowsCameraTransform;

		private readonly CameraPlanes _shadowCameraPlanes;

		private readonly UniversalRenderPipelineAsset _universalRenderPipelineAsset;

		private NativeArray<OcclusionObject> _occludees;

		private NativeArray<Bounds> _occludeesBounds;

		private NativeList<int> _renderersToEnableShadows;

		private NativeList<int> _renderersToDisableShadows;

		private NativeList<int> _dynamicRenderersToEnableShadows;

		private NativeList<int> _dynamicRenderersToDisableShadows;

		private JobHandle _jobHandle;

		public OccludeeShadowRenderer(Transform rootTransform, SoftwareOcclusionCullingData data, OccludeesStaticGeometry occludeesStaticGeometry, OccludeeRendererDynamicObjects occludeeRendererDynamicObjects)
		{
		}

		public void Update(Camera camera, NativeArray<Plane> cameraPlanes, float4x4 cameraViewProjection, int2 occlusionBuffer0Size, float2 occlusionViewport0Size, NativeArray<float> occlusionBuffer0, int2 occlusionBuffer1Size, float2 occlusionViewport1Size, NativeArray<float> occlusionBuffer1, int2 occlusionBuffer2Size, float2 occlusionViewport2Size, NativeArray<float> occlusionBuffer2, JobHandle cameraOcclusionBufferGeneration)
		{
		}

		public void LateUpdate()
		{
		}

		private JobHandle ScheduleShadowCulling(NativeArray<OcclusionObject> occludees, NativeArray<Bounds> occludeesBounds, NativeArray<bool> renderersShadowVisible, NativeList<int> renderersToEnableShadows, NativeList<int> renderersToDisableShadows, Camera camera, NativeArray<Plane> cameraPlanes, float4x4 cameraViewProjection, int2 occlusionBuffer0Size, float2 occlusionViewport0Size, NativeArray<float> occlusionBuffer0, int2 occlusionBuffer1Size, float2 occlusionViewport1Size, NativeArray<float> occlusionBuffer1, int2 occlusionBuffer2Size, float2 occlusionViewport2Size, NativeArray<float> occlusionBuffer2, JobHandle cameraOcclusionBufferGeneration)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		private void EnsureDynamicListsCapacity(int capacity)
		{
		}

		public void Dispose()
		{
		}
	}
}

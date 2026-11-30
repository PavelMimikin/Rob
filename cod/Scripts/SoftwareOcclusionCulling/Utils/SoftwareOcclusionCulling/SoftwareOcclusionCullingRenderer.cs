using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using Utils.Geometry;
using Utils.RealtimeLights;
using Utils.RenderersCullingSystem;
using Utils.SoftwareOcclusionCulling.Data;
using Utils.SoftwareOcclusionCulling.Debugger;
using Utils.SoftwareOcclusionCulling.OccludeeRenderers;
using Utils.SoftwareOcclusionCulling.OccludersRenderers;

namespace Utils.SoftwareOcclusionCulling
{
	public class SoftwareOcclusionCullingRenderer : IDisposable
	{
		private readonly Transform _rootTransform;

		private readonly SoftwareOcclusionCullingDebugger _softwareOcclusionCullingDebugger;

		private readonly CameraPlanes _cameraPlanes;

		private readonly SoftwareOcclusionCullingData _data;

		private readonly SoftwareOcclusionCullingSettings _settings;

		private readonly int _occlusionDepthWidth;

		private readonly int _occlusionDepthHeight;

		private readonly SoftwareOcclusionCullingControllerProfiler _jobWaitProfiler;

		private readonly int2[] _occlusionBuffersSizes;

		private readonly float2[] _occlusionViewportSizes;

		private readonly NativeArray<float>[] _occlusionBuffers;

		private NativeArray<float4> _frustumPlanes;

		private readonly OccludeesStaticGeometry _occludeesStaticGeometry;

		private readonly List<OccludeeRendererBase> _occludeeRenderers;

		private readonly OccludeeRendererDynamicObjects _occludeeRendererDynamicObjects;

		private readonly OccludeeRendererLights _occludeeRendererLights;

		private NativeArray<JobHandle> _occludeeRenderersJobsHandles;

		private readonly OccluderRenderer _occluderRenderer;

		private readonly int _bucketWidth;

		private readonly int _bucketHeight;

		private NativeArray<int2> _bucketsXStartEnd;

		private readonly NativeArray<float>[] _occlusionBufferBuckets;

		private readonly NativeArray<int>[] _occlusionBufferMaskBuckets;

		private NativeArray<JobHandle> _bucketJobsHandles;

		private JobHandle _jobHandle;

		private Camera _camera;

		private bool _jobsScheduled;

		private int _jobsScheduledFrame;

		private float _scheduledNearClipPlane;

		private float _scheduledFarClipPlane;

		private OccludeeShadowRenderer _shadowRenderer;

		private bool _previousIsShadowsEnabled;

		public SoftwareOcclusionCullingRenderer(Transform rootTransform, SoftwareOcclusionCullingSettings settings, SoftwareOcclusionCullingData data, SoftwareOcclusionCullingDebugger softwareOcclusionCullingDebugger, RealtimeLightsSettings realtimeLightsSettings, int screenWidth, int screenHeight)
		{
		}

		public void Update(RenderersCullingPreset ordinaryObjectsCullingPreset, RenderersCullingPreset hidingObjectsCullingPreset, bool isShadowsEnabled, bool additionalLightsEnabled)
		{
		}

		public void LateUpdate()
		{
		}

		public void Dispose()
		{
		}
	}
}

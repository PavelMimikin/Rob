using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using Utils.Geometry;
using Utils.RenderersCullingSystem;
using Utils.SoftwareOcclusionCulling.Data;

namespace Utils.SoftwareOcclusionCulling.OccludeeRenderers
{
	public abstract class OccludeeRendererBase
	{
		protected NativeArray<OcclusionObject> Occludees;

		protected NativeArray<OccludeeScreenSizeCullingMode> OccludeesScreenSizeCullingMode;

		protected NativeList<int> RenderersToEnable;

		protected NativeList<int> RenderersToDisable;

		public abstract void ChangeRenderersVisibility();

		public abstract void RecalculateBoundsAndOBBsIfObjectsMoved();

		protected abstract NativeArray<bool> GetRenderersVisible();

		protected virtual NativeArray<OcclusionObject> GetOccludees()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<OcclusionObject>);
		}

		protected virtual NativeArray<OccludeeScreenSizeCullingMode> GetOccludeesScreenSizeCullingMode()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<OccludeeScreenSizeCullingMode>);
		}

		protected void Initialize()
		{
		}

		public JobHandle CullOccludees(Camera camera, CameraPlanes cameraPlanes, float4x4 cameraViewProjection, RenderersCullingPreset ordinaryObjectsCullingPreset, RenderersCullingPreset hidingObjectsCullingPreset, float alwaysShowRenderersInRadius, int2 occlusionBuffer0Size, float2 occlusionViewport0Size, NativeArray<float> occlusionBuffer0, int2 occlusionBuffer1Size, float2 occlusionViewport1Size, NativeArray<float> occlusionBuffer1, int2 occlusionBuffer2Size, float2 occlusionViewport2Size, NativeArray<float> occlusionBuffer2, JobHandle lastDownsampleJobHandle)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		public void ClearPerFrameData()
		{
		}

		public virtual void Dispose(JobHandle jobHandle)
		{
		}
	}
}

using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using Utils.SoftwareOcclusionCulling.Data;

namespace Utils.SoftwareOcclusionCulling.OccludersRenderers
{
	public class OccluderRenderer
	{
		private NativeArray<float3> _occluderVertices;

		private NativeArray<int3> _occluderIndices;

		private NativeArray<bool> _occluderPerformBackFaceCulling;

		private NativeArray<int2> _chunkIndexStartAndCount;

		private NativeArray<Bounds> _chunkBounds;

		public readonly NativeList<OccluderTriangleRasterizationData>[] OccludersTriangleRasterizationDatasBuckets;

		public OccluderRenderer(SoftwareOcclusionCullingData data, int bucketsCount)
		{
		}

		public JobHandle ScheduleTransform(float nearClip, NativeArray<float4> frustumPlanes, NativeArray<Plane> planes, float4x4 cameraView, float4x4 cameraProjection, float4x4 occlusionBufferViewport, int2 occlusionBufferSize, int2 occlusionBufferBucketSize, NativeArray<int2> bucketsXStartEnd)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		public void ClearPerFrameData()
		{
		}

		public void Dispose(JobHandle jobHandle)
		{
		}
	}
}

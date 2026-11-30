using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using Utils.Geometry;

namespace Utils.LightProbesManager.CustomLightProbes
{
	public struct CustomLightProbesDataRuntime
	{
		public OrientedBoundingBox OBB;

		public float4x4 WorldToLocal;

		public NativeArray<float3> Vertices;

		public NativeArray<float3> HullRays;

		public NativeArray<LightAndOcclusionProbeData> LightAndOcclusionProbeDatas;

		public NativeArray<CustomLightProbesTetrahedron> Tetrahedrons;

		public int DefaultTetrahedronIndex;

		public CustomLightProbesDataRuntime(Transform transform, CustomLightProbesData data, Allocator allocator)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			OBB = default(OrientedBoundingBox);
			WorldToLocal = default(float4x4);
			Vertices = default(NativeArray<float3>);
			HullRays = default(NativeArray<float3>);
			LightAndOcclusionProbeDatas = default(NativeArray<LightAndOcclusionProbeData>);
			Tetrahedrons = default(NativeArray<CustomLightProbesTetrahedron>);
			DefaultTetrahedronIndex = 0;
		}

		public void Dispose(JobHandle jobHandle)
		{
		}
	}
}

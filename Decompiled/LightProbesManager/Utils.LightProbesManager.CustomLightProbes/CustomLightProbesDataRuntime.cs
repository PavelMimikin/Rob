using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using Utils.Geometry;

namespace Utils.LightProbesManager.CustomLightProbes;

public struct CustomLightProbesDataRuntime(Transform transform, CustomLightProbesData data, Allocator allocator)
{
	public OrientedBoundingBox OBB = default;

	public float4x4 WorldToLocal = default;

	public NativeArray<float3> Vertices = default;

	public NativeArray<float3> HullRays = default;

	public NativeArray<LightAndOcclusionProbeData> LightAndOcclusionProbeDatas = default;

	public NativeArray<CustomLightProbesTetrahedron> Tetrahedrons = default;

	public int DefaultTetrahedronIndex = 0;

	public void Dispose(JobHandle jobHandle)
	{
	}
}

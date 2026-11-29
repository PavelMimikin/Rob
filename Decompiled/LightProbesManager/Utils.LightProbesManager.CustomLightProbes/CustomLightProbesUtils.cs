using Unity.Collections;
using Unity.Mathematics;

namespace Utils.LightProbesManager.CustomLightProbes;

public static class CustomLightProbesUtils
{
	public const int IsOuterCell = -1;

	private const int _isOuterCellQuadraticPolynomial = -2;

	public static bool GetCustomLightProbe(NativeArray<CustomLightProbesTetrahedron> tetrahedrons, NativeArray<float3> vertices, NativeArray<float3> hullRays, NativeArray<LightAndOcclusionProbeData> lightAndOcclusionProbeDatas, int currentTetrahedronIndex, float3 position, out int tetrahedronIndex, out LightAndOcclusionProbeData lightAndOcclusionProbeData)
	{
		tetrahedronIndex = default;
		lightAndOcclusionProbeData = default;
		return false;
	}

	private static bool GetLightProbeInterpolationWeights(NativeArray<CustomLightProbesTetrahedron> tetrahedrons, NativeArray<float3> vertices, NativeArray<float3> hullRays, int currentTetrahedronIndex, float3 position, out int resultTetrahedronIndex, out float4 interpolationWeights)
	{
		resultTetrahedronIndex = default;
		interpolationWeights = default;
		return false;
	}

	private static float4 GetBarycentricCoordinates(CustomLightProbesTetrahedron tetrahedron, NativeArray<float3> vertices, NativeArray<float3> hullRays, float3 position)
	{
		return default;
	}

	private static float4 GetBarycentricCoordinatesForInnerTetrahedron(CustomLightProbesTetrahedron tetrahedron, NativeArray<float3> vertices, float3 position)
	{
		return default;
	}

	private static float4 GetBarycentricCoordinatesForOuterCell(CustomLightProbesTetrahedron tetrahedron, NativeArray<float3> vertices, NativeArray<float3> hullRays, float3 position)
	{
		return default;
	}

	private static float CubicPolynomialRoot(float a, float b, float c)
	{
		return 0f;
	}

	private static float cbrt(float x)
	{
		return 0f;
	}

	private static float QuadraticPolynomialRoot(float a, float b, float c)
	{
		return 0f;
	}

	private static float3 Barycentric(float3 position, float3 a, float3 b, float3 c)
	{
		return default;
	}

	public static void CalculateOuterCellMatrix(ref CustomLightProbesTetrahedron tetrahedron, float3[] vertices, float3[] hullRays)
	{
	}
}

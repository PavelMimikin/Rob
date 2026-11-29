using System;
using System.Numerics;

namespace Models.Physics.Shapes.Terrain;

public static class TerrainAdditionalDataBuilder
{
	public static float[] BuildEdgeAngles(float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, float[] terrainHeightData, byte[] terrainSurfaceTypeData)
	{
		return null;
	}

	private static float CalculateEdgeAngle(in Span<Vector3> triangle1, in Vector3 normal1, in Span<Vector3> triangle2, in Vector3 normal2, in Span<int> sharedVerticesA, in Span<int> sharedVerticesB)
	{
		return 0f;
	}
}

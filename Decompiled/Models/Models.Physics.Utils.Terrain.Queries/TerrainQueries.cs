using System.Numerics;

namespace Models.Physics.Utils.Terrain.Queries;

public static class TerrainQueries
{
	public static void OverlapsForSmallArea(in Vector3 queryMin, in Vector3 queryMax, in Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, float[] terrainHeightData, byte[] terrainSurfaceTypeData, TerrainOverlapsQueryResult result)
	{
	}
}

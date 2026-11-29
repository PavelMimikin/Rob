using System.Numerics;
using Models.Physics.Utils.Terrain;

namespace Models.Physics.RaycastTests;

public static class TerrainRaycastTest
{
	private static readonly TerrainSpatialTreeQueryResult _raycastQueryResult;

	public static bool Raycast(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, in Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, float[] terrainHeightData, float[] terrainSpatialTreeData, byte[] terrainSurfaceTypeData, out Vector3 contactPosition, out Vector3 contactNormal, out int aIndex, out int bIndex, out int cIndex)
	{
		contactPosition = default;
		contactNormal = default;
		aIndex = default;
		bIndex = default;
		cIndex = default;
		return false;
	}
}

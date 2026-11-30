using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.Physics.Utils.Terrain.Queries
{
	public static class TerrainQueries
	{
		public static void OverlapsForSmallArea([In][IsReadOnly] ref Vector3 queryMin, [In][IsReadOnly] ref Vector3 queryMax, [In][IsReadOnly] ref Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, float[] terrainHeightData, byte[] terrainSurfaceTypeData, TerrainOverlapsQueryResult result)
		{
		}
	}
}

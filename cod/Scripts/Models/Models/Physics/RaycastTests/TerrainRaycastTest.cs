using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Utils.Terrain;

namespace Models.Physics.RaycastTests
{
	public static class TerrainRaycastTest
	{
		private static readonly TerrainSpatialTreeQueryResult _raycastQueryResult;

		public static bool Raycast([In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, [In][IsReadOnly] ref Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, float[] terrainHeightData, float[] terrainSpatialTreeData, byte[] terrainSurfaceTypeData, out Vector3 contactPosition, out Vector3 contactNormal, out int aIndex, out int bIndex, out int cIndex)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			aIndex = default(int);
			bIndex = default(int);
			cIndex = default(int);
			return false;
		}
	}
}

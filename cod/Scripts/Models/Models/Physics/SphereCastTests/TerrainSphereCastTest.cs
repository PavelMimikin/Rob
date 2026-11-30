using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.SphereCastTests.Data;

namespace Models.Physics.SphereCastTests
{
	public static class TerrainSphereCastTest
	{
		public static void ClearResult(TerrainSphereCastTestResult result)
		{
		}

		public static bool TestOnShortDistance([In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, float[] terrainHeightData, byte[] terrainSurfaceTypeData, bool isHitCheckOnly, TerrainSphereCastTestResult result)
		{
			return false;
		}

		private static void AddContactToResult(int aIndex, int bIndex, int cIndex, [In][IsReadOnly] ref Vector3 contactPosition, [In][IsReadOnly] ref Vector3 contactNormal, float contactDistance, TerrainSphereCastTestResult result)
		{
		}
	}
}

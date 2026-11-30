using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.Physics.Shapes.Terrain
{
	public static class TerrainAdditionalDataBuilder
	{
		public static float[] BuildEdgeAngles(float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, float[] terrainHeightData, byte[] terrainSurfaceTypeData)
		{
			return null;
		}

		private static float CalculateEdgeAngle([In][IsReadOnly] ref Span<Vector3> triangle1, [In][IsReadOnly] ref Vector3 normal1, [In][IsReadOnly] ref Span<Vector3> triangle2, [In][IsReadOnly] ref Vector3 normal2, [In][IsReadOnly] ref Span<int> sharedVerticesA, [In][IsReadOnly] ref Span<int> sharedVerticesB)
		{
			return 0f;
		}
	}
}

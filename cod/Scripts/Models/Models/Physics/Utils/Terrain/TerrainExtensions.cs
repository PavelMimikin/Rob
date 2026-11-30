using System.Runtime.CompilerServices;

namespace Models.Physics.Utils.Terrain
{
	public static class TerrainExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int CalculateEdgeCount(int cellsCountX, int cellsCountZ)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void GetTriangleEdgeIndices(int triangleIndex, int cellsCountX, int cellsCountZ, out int abEdgeIndex, out int bcEdgeIndex, out int caEdgeIndex)
		{
			abEdgeIndex = default(int);
			bcEdgeIndex = default(int);
			caEdgeIndex = default(int);
		}
	}
}

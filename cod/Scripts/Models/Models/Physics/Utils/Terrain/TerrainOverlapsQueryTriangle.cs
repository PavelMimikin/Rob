using Unity.Mathematics;

namespace Models.Physics.Utils.Terrain
{
	public struct TerrainOverlapsQueryTriangle
	{
		public int TriangleIndex;

		public float3 LocalA;

		public float3 LocalB;

		public float3 LocalC;

		public int IndexA;

		public int IndexB;

		public int IndexC;
	}
}

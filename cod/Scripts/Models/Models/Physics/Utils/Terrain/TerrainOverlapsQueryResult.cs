namespace Models.Physics.Utils.Terrain
{
	public class TerrainOverlapsQueryResult
	{
		public int TrianglesCount;

		public TerrainOverlapsQueryTriangle[] Triangles;

		public TerrainOverlapsQueryResult(int capacity = 8)
		{
		}
	}
}

namespace Models.Physics.Utils.Terrain
{
	public class TerrainSpatialTreeQueryResult
	{
		public int TrianglesCount;

		public TerrainSpatialTreeTriangle[] Triangles;

		public TerrainSpatialTreeQueryResult(int capacity = 8)
		{
		}
	}
}

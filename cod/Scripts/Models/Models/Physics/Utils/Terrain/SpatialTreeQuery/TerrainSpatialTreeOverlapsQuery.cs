using System.Numerics;

namespace Models.Physics.Utils.Terrain.SpatialTreeQuery
{
	public class TerrainSpatialTreeOverlapsQuery : ITerrainSpatialTreeQuery
	{
		public Vector3 OverlapsMin;

		public Vector3 OverlapsMax;

		public bool Make(float minX, float minY, float minZ, float maxX, float maxY, float maxZ)
		{
			return false;
		}
	}
}

using System.Numerics;

namespace Models.Physics.Utils.Terrain.SpatialTreeQuery
{
	public class TerrainSpatialTreeRaycastQuery : ITerrainSpatialTreeQuery
	{
		public Vector3 RayFrom;

		public Vector3 RayDirection;

		public float RayLength;

		public bool Make(float minX, float minY, float minZ, float maxX, float maxY, float maxZ)
		{
			return false;
		}
	}
}

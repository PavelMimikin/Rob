namespace Models.Physics.Utils.Terrain.SpatialTreeQuery
{
	public interface ITerrainSpatialTreeQuery
	{
		bool Make(float minX, float minY, float minZ, float maxX, float maxY, float maxZ);
	}
}

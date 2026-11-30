using System.Collections.Generic;
using Models.Physics.RegularGrid.Data;

namespace Models.Physics.RegularGrid
{
	public interface IPhysicsRegularGrid
	{
		PhysicsRegularGridData Build(float startX, float startY, float startZ, float sizeX, float sizeY, float sizeZ, float nodeSize, int itemsStartCapacity = 32, int linksStartCapacity = 32);

		int Insert(PhysicsRegularGridData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, int userData = 0);

		void Remove(PhysicsRegularGridData data, int id);

		void Warp(PhysicsRegularGridData data, int id, float minX, float minY, float minZ, float maxX, float maxY, float maxZ);

		void RaycastQuery(PhysicsRegularGridData data, float rayFromX, float rayFromY, float rayFromZ, float rayDirectionX, float rayDirectionY, float rayDirectionZ, float rayLength, List<int> result);

		void OverlapsQuery(PhysicsRegularGridData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, List<int> result);
	}
}

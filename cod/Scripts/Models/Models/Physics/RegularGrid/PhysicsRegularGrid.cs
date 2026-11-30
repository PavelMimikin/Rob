using System;
using System.Collections.Generic;
using Models.Physics.RegularGrid.Data;

namespace Models.Physics.RegularGrid
{
	public class PhysicsRegularGrid : IPhysicsRegularGrid
	{
		private const int NullPtr = -1;

		public PhysicsRegularGridData Build(float startX, float startY, float startZ, float sizeX, float sizeY, float sizeZ, float nodeSize, int itemsStartCapacity = 32, int linksStartCapacity = 32)
		{
			return null;
		}

		public int Insert(PhysicsRegularGridData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, int userData = 0)
		{
			return 0;
		}

		public void Remove(PhysicsRegularGridData data, int id)
		{
		}

		public void Warp(PhysicsRegularGridData data, int id, float minX, float minY, float minZ, float maxX, float maxY, float maxZ)
		{
		}

		private void AddItemToNodes(PhysicsRegularGridData data, ref PhysicsRegularGridItemData item, int itemId)
		{
		}

		private void RemoveItemFromNodes(PhysicsRegularGridData data, ref PhysicsRegularGridItemData item)
		{
		}

		public void RaycastQuery(PhysicsRegularGridData data, float rayFromX, float rayFromY, float rayFromZ, float rayDirectionX, float rayDirectionY, float rayDirectionZ, float rayLength, List<int> result)
		{
		}

		private ValueTuple<int, float> CalculateGridCoordByPositionForRaycastQuery(float position, float startPosition, int dimensionNodesCount, float nodeSize, float invNodeSize)
		{
			return default(ValueTuple<int, float>);
		}

		public void OverlapsQuery(PhysicsRegularGridData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, List<int> result)
		{
		}

		private void CutRayToRegularGridSpace(ref PhysicsRegularGridRaycastData data, float regularGridPositionX, float regularGridPositionY, float regularGridPositionZ, float regularGridSizeX, float regularGridSizeY, float regularGridSizeZ)
		{
		}

		private bool RaycastAABB(ref PhysicsRegularGridRaycastData data)
		{
			return false;
		}
	}
}

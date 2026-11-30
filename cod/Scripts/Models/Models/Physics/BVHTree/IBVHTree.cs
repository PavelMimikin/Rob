using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.BVHTree.Utils;

namespace Models.Physics.BVHTree
{
	public interface IBVHTree
	{
		BVHTreeData BuildTree(int capacity);

		void ClearTree(BVHTreeData tree);

		void UpdateCapacityByMinNodesCount(BVHTreeData tree, int minNodesCount);

		int Insert(BVHTreeData tree, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, int userData = 0);

		void Remove(BVHTreeData tree, int id);

		void Warp(BVHTreeData tree, int id, float minX, float minY, float minZ, float maxX, float maxY, float maxZ);

		bool Move(BVHTreeData tree, int id, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, float movementX, float movementY, float movementZ);

		void RaycastQuery(BVHTreeData tree, float rayFromX, float rayFromY, float rayFromZ, float rayDirectionX, float rayDirectionY, float rayDirectionZ, float rayLength, List<int> result);

		void OverlapsQuery(BVHTreeData tree, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, List<int> result);

		bool IsOverlaps(BVHTreeData tree1, int treeId1, BVHTreeData tree2, int treeId2);

		bool RaycastCheck(BVHTreeData tree, int treeId, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength);

		int CalculateNodesCount(BVHTreeData tree);

		int CalculateLeafsCount(BVHTreeData tree);

		void SetLeafNodeUnsafe(BVHTreeData tree, int id, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, int parent, int userData);

		void SetInternalNodeUnsafe(BVHTreeData tree, int id, int parent, int child1, int child2);

		List<BVHTreeBuildOutputItem> BuildTreeWithTopDownAlgorithm(List<BVHTreeBuildInputItem> input, int iterations, float limitLeftX, float limitRightX, float limitLeftY, float limitRightY, float limitLeftZ, float limitRightZ);
	}
}

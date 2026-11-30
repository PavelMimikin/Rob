using Unity.Collections;

namespace Utils.Constraints.Data
{
	public struct ConstraintIslandData
	{
		[ReadOnly]
		public int HierarchyNodesStartIndex;

		[ReadOnly]
		public int HierarchyNodesCount;

		[ReadOnly]
		public int AimConstraintsStartIndex;

		[ReadOnly]
		public int AimConstraintsCount;

		[ReadOnly]
		public int PositionConstraintsStartIndex;

		[ReadOnly]
		public int PositionConstraintsCount;

		[ReadOnly]
		public int LookAtConstraintsStartIndex;

		[ReadOnly]
		public int LookAtConstraintsCount;
	}
}

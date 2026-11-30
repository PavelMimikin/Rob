using Unity.Collections;
using Unity.Mathematics;

namespace Utils.Constraints.Data
{
	public struct ConstraintHierarchyNodeData
	{
		[ReadOnly]
		public int ParentNodeEntityId;

		[ReadOnly]
		public int NodeEntityId;

		[ReadOnly]
		public float3 LocalPosition;

		[ReadOnly]
		public quaternion LocalOrientation;
	}
}

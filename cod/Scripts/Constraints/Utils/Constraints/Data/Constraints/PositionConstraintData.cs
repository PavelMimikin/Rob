using Unity.Collections;
using Unity.Mathematics;

namespace Utils.Constraints.Data.Constraints
{
	public struct PositionConstraintData
	{
		[ReadOnly]
		public int ConstraintEntityId;

		[ReadOnly]
		public int TargetEntityId;

		[ReadOnly]
		public float3 PositionOffset;
	}
}

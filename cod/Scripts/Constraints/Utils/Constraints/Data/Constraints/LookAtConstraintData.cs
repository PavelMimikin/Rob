using Unity.Collections;
using Unity.Mathematics;

namespace Utils.Constraints.Data.Constraints
{
	public struct LookAtConstraintData
	{
		[ReadOnly]
		public int ConstraintEntityId;

		[ReadOnly]
		public int TargetEntityId;

		[ReadOnly]
		public quaternion RotationOffset;
	}
}

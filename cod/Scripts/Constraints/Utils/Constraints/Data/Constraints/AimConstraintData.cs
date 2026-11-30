using Unity.Collections;
using Unity.Mathematics;

namespace Utils.Constraints.Data.Constraints
{
	public struct AimConstraintData
	{
		[ReadOnly]
		public float3x3 InitRotationMatrix;

		[ReadOnly]
		public int UpReferenceEntityId;

		[ReadOnly]
		public float3 UpReferenceLocalVector;

		[ReadOnly]
		public int ConstraintEntityId;

		[ReadOnly]
		public int TargetEntityId;

		[ReadOnly]
		public quaternion RotationOffset;
	}
}

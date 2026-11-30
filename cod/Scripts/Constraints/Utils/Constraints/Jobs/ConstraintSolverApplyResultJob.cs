using Unity.Burst;
using Unity.Collections;
using UnityEngine.Jobs;
using Utils.Constraints.Data;

namespace Utils.Constraints.Jobs
{
	[BurstCompile]
	public struct ConstraintSolverApplyResultJob : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<int> EntitiesTransformsIndexToEntityId;

		[ReadOnly]
		[NativeDisableParallelForRestriction]
		public NativeArray<ConstraintEntityData> Entities;

		public void Execute(int index, TransformAccess transform)
		{
		}
	}
}

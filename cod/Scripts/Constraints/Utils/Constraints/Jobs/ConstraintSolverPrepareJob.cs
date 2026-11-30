using Unity.Burst;
using Unity.Collections;
using UnityEngine.Jobs;
using Utils.Constraints.Data;

namespace Utils.Constraints.Jobs
{
	[BurstCompile]
	public struct ConstraintSolverPrepareJob : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<int> EntitiesTransformsIndexToEntityId;

		[WriteOnly]
		[NativeDisableParallelForRestriction]
		public NativeArray<ConstraintEntityData> Entities;

		public void Execute(int index, TransformAccess transform)
		{
		}
	}
}

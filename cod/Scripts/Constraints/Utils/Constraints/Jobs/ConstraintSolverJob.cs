using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Utils.Constraints.Data;
using Utils.Constraints.Data.Constraints;

namespace Utils.Constraints.Jobs
{
	[BurstCompile]
	public struct ConstraintSolverJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<ConstraintIslandData> Islands;

		[ReadOnly]
		public NativeArray<ConstraintHierarchyNodeData> HierarchyNodes;

		[ReadOnly]
		public NativeArray<AimConstraintData> AimConstraints;

		[ReadOnly]
		public NativeArray<PositionConstraintData> PositionConstraints;

		[ReadOnly]
		public NativeArray<LookAtConstraintData> LookAtConstraints;

		public NativeArray<ConstraintEntityData> Entities;

		[ReadOnly]
		public int IterationsCount;

		public void Execute(int index)
		{
		}

		private static void SolveIsland([In][IsReadOnly] ref ReadOnlySpan<ConstraintHierarchyNodeData> hierarchyNodes, [In][IsReadOnly] ref ReadOnlySpan<AimConstraintData> aimConstraints, [In][IsReadOnly] ref ReadOnlySpan<PositionConstraintData> positionConstraints, [In][IsReadOnly] ref ReadOnlySpan<LookAtConstraintData> lookAtConstraints, [In][IsReadOnly] ref Span<ConstraintEntityData> entities, int iterationsCount)
		{
		}

		private static bool SolveAimConstraint([In][IsReadOnly] ref AimConstraintData aimConstraint, [In][IsReadOnly] ref Span<ConstraintEntityData> entities)
		{
			return false;
		}

		private static bool SolvePositionConstraint([In][IsReadOnly] ref PositionConstraintData positionConstraint, [In][IsReadOnly] ref Span<ConstraintEntityData> entities)
		{
			return false;
		}

		private static bool SolveLookAtConstraint([In][IsReadOnly] ref LookAtConstraintData lookAtConstraint, [In][IsReadOnly] ref Span<ConstraintEntityData> entities)
		{
			return false;
		}

		private static void UpdateHierarchyNode([In][IsReadOnly] ref ConstraintHierarchyNodeData hierarchyNode, [In][IsReadOnly] ref Span<ConstraintEntityData> entities)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool Approximately([In][IsReadOnly] ref float3 v1, [In][IsReadOnly] ref float3 v2, float eps)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool Approximately([In][IsReadOnly] ref quaternion q1, [In][IsReadOnly] ref quaternion q2, float eps)
		{
			return false;
		}
	}
}

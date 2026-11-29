using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Utils.Constraints.Data;
using Utils.Constraints.Data.Constraints;

namespace Utils.Constraints.Jobs;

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

	private static void SolveIsland(in ReadOnlySpan<ConstraintHierarchyNodeData> hierarchyNodes, in ReadOnlySpan<AimConstraintData> aimConstraints, in ReadOnlySpan<PositionConstraintData> positionConstraints, in ReadOnlySpan<LookAtConstraintData> lookAtConstraints, in Span<ConstraintEntityData> entities, int iterationsCount)
	{
	}

	private static bool SolveAimConstraint(in AimConstraintData aimConstraint, in Span<ConstraintEntityData> entities)
	{
		return false;
	}

	private static bool SolvePositionConstraint(in PositionConstraintData positionConstraint, in Span<ConstraintEntityData> entities)
	{
		return false;
	}

	private static bool SolveLookAtConstraint(in LookAtConstraintData lookAtConstraint, in Span<ConstraintEntityData> entities)
	{
		return false;
	}

	private static void UpdateHierarchyNode(in ConstraintHierarchyNodeData hierarchyNode, in Span<ConstraintEntityData> entities)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool Approximately(in float3 v1, in float3 v2, float eps)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool Approximately(in quaternion q1, in quaternion q2, float eps)
	{
		return false;
	}
}

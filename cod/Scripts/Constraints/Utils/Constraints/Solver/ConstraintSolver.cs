using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;
using Utils.Constraints.Components;
using Utils.Constraints.Data;

namespace Utils.Constraints.Solver
{
	public static class ConstraintSolver
	{
		public static ConstraintSolverData BuildData(int islandsCapacity = 16, int constraintsCapacity = 16, int entitiesCapacity = 16, int hierarchyNodesCapacity = 16)
		{
			return null;
		}

		public static void FreeData(ConstraintSolverData data)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddConstraintIsland(ConstraintSolverData data, ConstraintIslandComponent islandComponent)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RemoveConstraintIsland(ConstraintSolverData data, ConstraintIslandComponent islandComponent)
		{
		}

		[Conditional("DEVELOP")]
		private static void ConstraintIslandValidation(ConstraintSolverData data, ConstraintIslandComponent islandComponent)
		{
		}

		[Conditional("DEVELOP")]
		private static void HierarchyNodeValidation(GameObject context, [In][IsReadOnly] ref ConstraintHierarchyNodeComponentData hierarchyNodeComponentData)
		{
		}

		private static int AddHierarchyNode(ConstraintSolverData data, [In][IsReadOnly] ref ConstraintHierarchyNodeComponentData hierarchyNodeComponentData)
		{
			return 0;
		}

		private static void RemoveHierarchyNode(ConstraintSolverData data, int id)
		{
		}

		[Conditional("DEVELOP")]
		private static void AimConstraintValidation(GameObject context, AimConstraintComponent aimConstraint)
		{
		}

		private static int AddAimConstraint(ConstraintSolverData data, AimConstraintComponent aimConstraint)
		{
			return 0;
		}

		private static void RemoveAimConstraint(ConstraintSolverData data, int id)
		{
		}

		[Conditional("DEVELOP")]
		private static void PositionConstraintValidation(GameObject context, PositionConstraintComponent positionConstraint)
		{
		}

		private static int AddPositionConstraint(ConstraintSolverData data, PositionConstraintComponent positionConstraint)
		{
			return 0;
		}

		private static void RemovePositionConstraint(ConstraintSolverData data, int id)
		{
		}

		[Conditional("DEVELOP")]
		private static void LookAtConstraintValidation(GameObject context, LookAtConstraintComponent lookAtConstraint)
		{
		}

		private static int AddLookAtConstraint(ConstraintSolverData data, LookAtConstraintComponent lookAtConstraint)
		{
			return 0;
		}

		private static void RemoveLookAtConstraint(ConstraintSolverData data, int id)
		{
		}

		private static int AddConstraintEntity(ConstraintSolverData data, Transform entityTransform)
		{
			return 0;
		}

		private static void RemoveConstraintEntity(ConstraintSolverData data, int id)
		{
		}

		public static void SetEnabledForConstraintIsland(ConstraintSolverData data, ConstraintIslandComponent islandComponent, bool value)
		{
		}

		public static void Solve(ConstraintSolverData data, int iterationsCount, int prepareBatchSize, int solveBatchSize)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void UpdateCapacityForNativeArray<T>(ref NativeArray<T> array, int capacity) where T : struct
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void ResizeNativeArray<T>(ref NativeArray<T> array, int capacity) where T : struct
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void DisposeNativeArray<T>(ref NativeArray<T> array) where T : struct
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void DisposeTransformAccessArray(ref TransformAccessArray array)
		{
		}
	}
}

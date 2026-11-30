using System.Collections.Generic;
using Models.Physics.Collections.Data;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;
using Utils.Constraints.Data.Constraints;

namespace Utils.Constraints.Data
{
	public class ConstraintSolverData
	{
		public PhysicsLinkedListData<ConstraintIslandSolverData> Islands;

		public Dictionary<Transform, int> IslandParentToId;

		public PhysicsLinkedListData<ConstraintHierarchyNodeData> HierarchyNodes;

		public PhysicsLinkedListData<AimConstraintData> AimConstraints;

		public PhysicsLinkedListData<PositionConstraintData> PositionConstraints;

		public PhysicsLinkedListData<LookAtConstraintData> LookAtConstraints;

		public PhysicsLinkedListLinksData Entities;

		public Dictionary<Transform, int> EntityTransformToId;

		public int[] EntityIdToJobEntitiesTransformsIndex;

		public int[] EntityIdToUseCounter;

		public NativeArray<ConstraintIslandData> JobIslands;

		public NativeArray<ConstraintHierarchyNodeData> JobHierarchyNodes;

		public NativeArray<AimConstraintData> JobAimConstraints;

		public NativeArray<PositionConstraintData> JobPositionConstraints;

		public NativeArray<LookAtConstraintData> JobLookAtConstraints;

		public NativeArray<ConstraintEntityData> JobEntities;

		public TransformAccessArray JobEntitiesTransforms;

		public NativeArray<int> JobEntitiesTransformsIndexToEntityId;
	}
}

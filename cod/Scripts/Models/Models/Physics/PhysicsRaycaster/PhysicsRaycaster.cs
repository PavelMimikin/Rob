using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.BVHTree;
using Models.Physics.PhysicsBodies;
using Models.Physics.RegularGrid;
using Models.Physics.RegularGrid.Data;
using Models.Physics.RigidBodies.Data;
using Models.Physics.Scene;
using Models.Physics.Shapes.Data;
using Models.Physics.StaticBodies.Data;
using Models.Physics.StaticShapes.Data;
using Models.Physics.Types;
using Models.Physics.Utils;

namespace Models.Physics.PhysicsRaycaster
{
	public class PhysicsRaycaster : IPhysicsRaycaster
	{
		private readonly IBVHTree _tree;

		private readonly IPhysicsRegularGrid _regularGrid;

		private readonly List<int> _queryResult;

		private readonly List<PhysicsBodyId> _broadPhaseBodiesResult;

		public PhysicsRaycaster(IBVHTree tree, IPhysicsRegularGrid regularGrid)
		{
		}

		public void Raycast(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void RaycastBakedStatic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void RaycastRuntimeStatic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void RaycastRuntimeDynamic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void RaycastStatic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void RaycastDynamic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void RaycastBody(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, PhysicsBodyId bodyId, bool calculateSurfaceType, RaycastResult result)
		{
		}

		[Conditional("DEVELOP")]
		private static void RaycastParamsValidation([In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength)
		{
		}

		private void RaycastTree(BVHTreeData treeData, PhysicsShapesData shapesData, RigidBodyData[] bodiesNodes, PhysicsBodyIdType bodyIdType, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		private void RaycastStaticTree(BVHTreeData treeData, PhysicsStaticShapesData shapesData, StaticBodyData[] bodiesNodes, PhysicsBodyIdType bodyIdType, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		private void RaycastRegularGrid(PhysicsRegularGridData regularGridData, PhysicsShapesData shapesData, RigidBodyData[] bodiesNodes, PhysicsBodyIdType bodyIdType, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		private void RaycastTreeBroadPhase(BVHTreeData treeData, RigidBodyData[] bodiesNodes, PhysicsBodyIdType bodyIdType, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, HashSet<PhysicsBodyId> ignoreBodies)
		{
		}

		private void RaycastStaticTreeBroadPhase(BVHTreeData treeData, StaticBodyData[] bodiesNodes, PhysicsBodyIdType bodyIdType, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, HashSet<PhysicsBodyId> ignoreBodies)
		{
		}

		private void RaycastRegularGridBroadPhase(PhysicsRegularGridData regularGridData, RigidBodyData[] bodiesNodes, PhysicsBodyIdType bodyIdType, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, HashSet<PhysicsBodyId> ignoreBodies)
		{
		}

		private void RaycastBodiesNarrowPhase(PhysicsShapesData shapesData, RigidBodyData[] bodiesNodes, PhysicsBodyIdType bodyIdType, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> hitTypeFilter, bool calculateSurfaceType, RaycastResult result)
		{
		}

		private void RaycastStaticBodiesNarrowPhase(PhysicsStaticShapesData shapesData, StaticBodyData[] bodiesNodes, PhysicsBodyIdType bodyIdType, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> hitTypeFilter, bool calculateSurfaceType, RaycastResult result)
		{
		}

		private void RaycastSingleShapeNarrowPhase(PhysicsShapesData shapesData, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, ref RigidBodyData body, PhysicsBodyId bodyId, Func<int, bool> hitTypeFilter, bool calculateSurfaceType, RaycastResult result)
		{
		}

		private void RaycastCompoundShapeNarrowPhase(PhysicsShapesData shapesData, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, ref RigidBodyData body, PhysicsBodyId bodyId, Func<int, bool> hitTypeFilter, bool calculateSurfaceType, RaycastResult result)
		{
		}

		void IPhysicsRaycaster.Raycast(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		void IPhysicsRaycaster.RaycastBakedStatic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		void IPhysicsRaycaster.RaycastRuntimeStatic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		void IPhysicsRaycaster.RaycastRuntimeDynamic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		void IPhysicsRaycaster.RaycastStatic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		void IPhysicsRaycaster.RaycastDynamic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		void IPhysicsRaycaster.RaycastBody(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, PhysicsBodyId bodyId, bool calculateSurfaceType, RaycastResult result)
		{
		}
	}
}

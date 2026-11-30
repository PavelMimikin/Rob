using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils;
using Models.Physics.BVHTree;
using Models.Physics.Collections.Data;
using Models.Physics.PhysicsBodies;
using Models.Physics.RegularGrid;
using Models.Physics.RegularGrid.Data;
using Models.Physics.RigidBodies.Data;
using Models.Physics.Scene;
using Models.Physics.StaticBodies.Data;
using Models.Physics.Types;

namespace Models.Physics.PhysicsOverlaps
{
	public class PhysicsOverlaps : IPhysicsOverlaps
	{
		private readonly IBVHTree _bvhTree;

		private readonly IPhysicsRegularGrid _regularGrid;

		private readonly List<int> _queryResult;

		public PhysicsOverlaps(IBVHTree bvhTree, IPhysicsRegularGrid regularGrid)
		{
		}

		public void Overlaps(PhysicsData data, [In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void Overlaps(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsBakedStatic(PhysicsData data, [In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsBakedStatic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsRuntimeStatic(PhysicsData data, [In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsRuntimeStatic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsRuntimeDynamic(PhysicsData data, [In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsRuntimeDynamic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsRuntime(PhysicsData data, [In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsRuntime(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsStatic(PhysicsData data, [In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsStatic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		private void OverlapsAABBTree(BVHTreeData tree, PhysicsLinkedListData<RigidBodyData> bodiesData, PhysicsBodyIdType bodyIdType, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		private void OverlapsAABBStaticTree(BVHTreeData treeData, PhysicsLinkedListData<StaticBodyData> bodiesData, PhysicsBodyIdType bodyIdType, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		private void OverlapsAABBRegularGrid(PhysicsRegularGridData regularGridData, PhysicsLinkedListData<RigidBodyData> bodiesData, PhysicsBodyIdType bodyIdType, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		void IPhysicsOverlaps.Overlaps(PhysicsData data, [In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		void IPhysicsOverlaps.OverlapsBakedStatic(PhysicsData data, [In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		void IPhysicsOverlaps.OverlapsRuntimeStatic(PhysicsData data, [In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		void IPhysicsOverlaps.OverlapsRuntimeDynamic(PhysicsData data, [In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		void IPhysicsOverlaps.OverlapsRuntime(PhysicsData data, [In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		void IPhysicsOverlaps.OverlapsStatic(PhysicsData data, [In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}
	}
}

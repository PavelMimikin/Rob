using System.Runtime.CompilerServices;
using Models.Physics.BVHTree;
using Models.Physics.Collections.Data;
using Models.Physics.Delegates;
using Models.Physics.RegularGrid.Data;
using Models.Physics.Scene;
using Models.Physics.Shapes.Data;

namespace Models.Physics.Snapshots
{
	public static class PhysicsSnapshots
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsData BuildQueriesSnapshotStorageForPhysicsData(int capacity = 32)
		{
			return null;
		}

		public static BVHTreeData BuildSnapshotStorageForBVHTreeData(int capacity)
		{
			return null;
		}

		public static PhysicsRegularGridData BuildSnapshotStorageForPhysicsRegularGridData(int nodesCapacity, int itemsCapacity, int linksCapacity)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsShapesData BuildSnapshotStorageForPhysicsShapesData(int playerShapesCapacity, int sphereShapesCapacity, int boxShapesCapacity, int roundedBoxShapesCapacity, int triangleShapesCapacity, int capsuleShapesCapacity, int hullShapesCapacity, int terrainShapesCapacity, int compoundShapesCapacity, int hullDataCapacity, int localTransformsCapacity, int compoundItemsCapacity)
		{
			return null;
		}

		public static PhysicsShapeLinkedListData<T> BuildSnapshotStorageForPhysicsShapeLinkedListData<T>(int capacity) where T : struct
		{
			return null;
		}

		public static PhysicsLinkedListData<T> BuildSnapshotStorageForPhysicsLinkedListData<T>(int capacity) where T : struct
		{
			return null;
		}

		public static PhysicsLinkedListLinksData BuildSnapshotStorageForPhysicsLinkedListLinksData(int capacity)
		{
			return null;
		}

		public static void MakeQueriesSnapshotForPhysicsData(PhysicsData source, PhysicsData destination)
		{
		}

		public static void MakeSnapshotForBVHTreeData(BVHTreeData source, BVHTreeData destination)
		{
		}

		public static void MakeSnapshotForPhysicsRegularGridData(PhysicsRegularGridData source, PhysicsRegularGridData destination)
		{
		}

		public static void MakeSnapshotForPhysicsShapesData(PhysicsShapesData source, PhysicsShapesData destination)
		{
		}

		public static void MakeSnapshotForPhysicsShapeLinkedListData<T>(PhysicsShapeLinkedListData<T> source, PhysicsShapeLinkedListData<T> destination) where T : struct
		{
		}

		public static void MakeSnapshotForPhysicsLinkedListData<T>(PhysicsLinkedListData<T> source, PhysicsLinkedListData<T> destination) where T : struct
		{
		}

		public static void MakeSnapshotForPhysicsLinkedListData<T>(PhysicsLinkedListData<T> source, PhysicsLinkedListData<T> destination, PhysicsDelegates.Copy<T> handler) where T : struct
		{
		}

		public static void MakeSnapshotForPhysicsLinkedListLinksData(PhysicsLinkedListLinksData source, PhysicsLinkedListLinksData destination)
		{
		}
	}
}

using System.Runtime.CompilerServices;
using Models.Physics.BVHTree;
using Models.Physics.Collections.Data;
using Models.Physics.Constraints.Data;
using Models.Physics.Delegates;
using Models.Physics.RegularGrid.Data;
using Models.Physics.Scene;
using Models.Physics.Shapes.Data;

namespace Models.Physics.Copy
{
	public static class PhysicsCopy
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsData CopyPhysicsData(PhysicsData source)
		{
			return null;
		}

		public static BVHTreeData CopyBVHTreeData(BVHTreeData source)
		{
			return null;
		}

		public static PhysicsRegularGridData CopyPhysicsRegularGridData(PhysicsRegularGridData source)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsShapesData CopyPhysicsShapesData(PhysicsShapesData source)
		{
			return null;
		}

		public static PhysicsShapeLinkedListData<T> CopyPhysicsShapeLinkedListData<T>(PhysicsShapeLinkedListData<T> source) where T : struct
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsConstraintsData CopyPhysicsConstraintsData(PhysicsConstraintsData source)
		{
			return null;
		}

		public static PhysicsLinkedListData<T> CopyPhysicsLinkedListData<T>(PhysicsLinkedListData<T> source) where T : struct
		{
			return null;
		}

		public static PhysicsLinkedListData<T> CopyPhysicsLinkedListData<T>(PhysicsLinkedListData<T> source, PhysicsDelegates.Copy<T> handler) where T : struct
		{
			return null;
		}

		public static PhysicsLinkedListLinksData CopyPhysicsLinkedListData(PhysicsLinkedListLinksData source)
		{
			return null;
		}

		public static PhysicsListData<T> CopyPhysicsListData<T>(PhysicsListData<T> source) where T : struct
		{
			return null;
		}

		public static PhysicsQueueData<T> CopyPhysicsQueueData<T>(PhysicsQueueData<T> source) where T : struct
		{
			return null;
		}

		public static void CopyTerrainShapeData(ref TerrainShapeData source, ref TerrainShapeData destination)
		{
		}

		public static void CopyArray<T>(ref T[] source, ref T[] destination) where T : struct
		{
		}

		public static void CopyArray<T>(ref T[] source, ref T[] destination, PhysicsDelegates.Copy<T> handler) where T : struct
		{
		}
	}
}

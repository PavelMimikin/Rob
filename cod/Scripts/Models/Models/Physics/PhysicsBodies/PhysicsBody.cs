using System.Runtime.CompilerServices;
using Models.MathUtils;
using Models.Physics.BVHTree;
using Models.Physics.Collections.Data;
using Models.Physics.RegularGrid.Data;
using Models.Physics.RigidBodies.Data;
using Models.Physics.Scene;
using Models.Physics.Shapes.Data;
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.StaticBodies.Data;
using Models.Physics.StaticShapes.Data;

namespace Models.Physics.PhysicsBodies
{
	public static class PhysicsBody
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsBakedBody(PhysicsBodyId bodyId)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsRuntimeBody(PhysicsBodyId bodyId)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsLinkedListData<RigidBodyData> GetRuntimeBodies(PhysicsData data, PhysicsBodyId bodyId)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsLinkedListData<StaticBodyData> GetBakedBodies(PhysicsData data, PhysicsBodyId bodyId)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref RigidBodyData GetRuntimeBody(PhysicsData data, PhysicsBodyId bodyId)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref StaticBodyData GetBakedBody(PhysicsData data, PhysicsBodyId bodyId)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BVHTreeData GetRuntimeTree(PhysicsData data, PhysicsBodyId bodyId)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsRegularGridData GetRuntimeRegularGrid(PhysicsData data, PhysicsBodyId bodyId)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BVHTreeData GetBakedTree(PhysicsData data, PhysicsBodyId bodyId)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool UsesTree(PhysicsBodyId bodyId)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool UsesRegularGrid(PhysicsBodyId bodyId)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BVHTreeData GetTree(PhysicsData data, PhysicsBodyId bodyId)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsRegularGridData GetRegularGrid(PhysicsData data, PhysicsBodyId bodyId)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsShapesData GetRuntimeShapes(PhysicsData data, PhysicsBodyId bodyId)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsStaticShapesData GetBakedShapes(PhysicsData data, PhysicsBodyId bodyId)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsLinkedListData<HullShapeData> GetRuntimeHullData(PhysicsData data, PhysicsBodyId bodyId)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsLinkedListData<HullShapeData> GetBakedHullData(PhysicsData data, PhysicsBodyId bodyId)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref RigidBodyData GetRuntimeBodyRef(PhysicsData data, PhysicsBodyId bodyId)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref StaticBodyData GetBakedBodyRef(PhysicsData data, PhysicsBodyId bodyId)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref PlayerShapeData GetRuntimeBodyPlayerShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref PlayerShapeData GetRuntimeBodyPlayerShapeRef(PhysicsData data, PhysicsBodyId bodyId)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref SphereShapeData GetRuntimeBodySphereShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref BoxShapeData GetRuntimeBodyBoxShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref RoundedBoxShapeData GetRuntimeBodyRoundedBoxShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref TriangleShapeData GetRuntimeBodyTriangleShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref CapsuleShapeData GetRuntimeBodyCapsuleShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref RuntimeHullShapeData GetRuntimeBodyHullShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref TerrainShapeData GetRuntimeBodyTerrainShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref StaticBoxShapeData GetBakedBodyBoxShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref StaticTriangleShapeData GetBakedBodyTriangleShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref StaticCapsuleShapeData GetBakedBodyCapsuleShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref StaticHullShapeData GetBakedBodyHullShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static AABB GetSpatialStructAABB(PhysicsData data, PhysicsBodyId bodyId)
		{
			return default(AABB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetBodyType(PhysicsData data, PhysicsBodyId bodyId)
		{
			return 0;
		}
	}
}

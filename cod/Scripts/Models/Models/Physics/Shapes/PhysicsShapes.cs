using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils;
using Models.Physics.Collections.Data;
using Models.Physics.Shapes.Compound;
using Models.Physics.Shapes.Data;
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.Types;

namespace Models.Physics.Shapes
{
	public static class PhysicsShapes
	{
		public const int LocalTransformNullId = -1;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsShapesData BuildData(int playerCapacity, int sphereCapacity, int boxCapacity, int roundedBoxCapacity, int triangleCapacity, int capsuleCapacity, int hullCapacity, int hullDataCapacity, int terrainCapacity, int compoundCapacity, int localTransformCapacity, int compoundItemCapacity)
		{
			return null;
		}

		private static PhysicsShapeLinkedListData<T> BuildShapeLinkedListData<T>(int capacity) where T : struct
		{
			return null;
		}

		public static int AddPlayerShape(PhysicsShapesData data, float length, float radius, [In][IsReadOnly] ref Vector3 localPosition, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddPlayerShape(PhysicsShapesData data, float length, float radius, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		private static int AddPlayerShape(PhysicsShapesData data, float length, float radius, int localTransformId, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public static int AddSphereShape(PhysicsShapesData data, float radius, [In][IsReadOnly] ref Vector3 localPosition, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddSphereShape(PhysicsShapesData data, float radius, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		private static int AddSphereShape(PhysicsShapesData data, float radius, int localTransformId, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public static int AddBoxShape(PhysicsShapesData data, float width, float height, float length, [In][IsReadOnly] ref Vector3 localPosition, [In][IsReadOnly] ref Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddBoxShape(PhysicsShapesData data, float width, float height, float length, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		private static int AddBoxShape(PhysicsShapesData data, float width, float height, float length, int localTransformId, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public static int AddRoundedBoxShape(PhysicsShapesData data, float width, float height, float length, float roundRadius, [In][IsReadOnly] ref Vector3 localPosition, [In][IsReadOnly] ref Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddRoundedBoxShape(PhysicsShapesData data, float width, float height, float length, float roundRadius, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		private static int AddRoundedBoxShape(PhysicsShapesData data, float width, float height, float length, float roundRadius, int localTransformId, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public static int AddTriangleShape(PhysicsShapesData data, [In][IsReadOnly] ref Vector3 worldPositionA, [In][IsReadOnly] ref Vector3 worldPositionB, [In][IsReadOnly] ref Vector3 worldPositionC, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public static int AddCapsuleShape(PhysicsShapesData data, float length, float radius, [In][IsReadOnly] ref Vector3 localPosition, [In][IsReadOnly] ref Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddCapsuleShape(PhysicsShapesData data, float length, float radius, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		private static int AddCapsuleShape(PhysicsShapesData data, float length, float radius, int localTransformId, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public static int AddHullShape(PhysicsShapesData data, int hullDataId, [In][IsReadOnly] ref Vector3 localPosition, [In][IsReadOnly] ref Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddHullShape(PhysicsShapesData data, int hullDataId, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		private static int AddHullShape(PhysicsShapesData data, int hullDataId, int localTransformId, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public static int AddTerrain(PhysicsShapesData data, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float thickness, float restitution, float friction, float[] heightData, float[] spatialTreeData, byte[] surfaceTypeData, byte[] runtimeSurfaceTypeData, float[] edgeAnglesData)
		{
			return 0;
		}

		private static void RecalculateTerrainAABBOffsets(ref TerrainShapeData data)
		{
		}

		public static int AddCompound(PhysicsShapesData data, CompoundShape compoundShape)
		{
			return 0;
		}

		private static void RecalculateCompoundLocalBoundingBox(PhysicsShapesData data, ref CompoundShapeData compound)
		{
		}

		private static int AddLocalTransform(PhysicsShapesData data, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddHullData(PhysicsShapesData data, [In][IsReadOnly] ref HullShapeData hullData)
		{
			return 0;
		}

		private static int AddEmptyShapeToList<T>(PhysicsShapeLinkedListData<T> data) where T : struct
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ChangePlayerShape(ref PlayerShapeData playerShape, float length, float radius)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ChangeSphereShape(ref SphereShapeData sphereShape, float radius)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ChangeBoxShape(ref BoxShapeData boxShape, float width, float height, float length)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ChangeRoundedBoxShape(ref RoundedBoxShapeData roundedBoxShape, float width, float height, float length, float roundRadius)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ChangeTriangleShape(ref TriangleShapeData triangleShape, [In][IsReadOnly] ref Vector3 worldPositionA, [In][IsReadOnly] ref Vector3 worldPositionB, [In][IsReadOnly] ref Vector3 worldPositionC)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ChangeCapsuleShape(ref CapsuleShapeData capsuleShape, float length, float radius)
		{
		}

		public static void RemoveShape(PhysicsShapesData data, ShapeType type, int id)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void RemoveShape<T>(PhysicsLinkedListData<T> list, int id) where T : struct
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void RemoveShape<T>(PhysicsShapeLinkedListData<T> list, PhysicsLinkedListData<PhysicsShapeLocalTransformData> localTransforms, int id) where T : struct
		{
		}

		private static void RemoveCompoundShape(PhysicsShapesData data, int id)
		{
		}

		private static void RemoveLocalTransform(PhysicsLinkedListData<PhysicsShapeLocalTransformData> localTransforms, int id)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RemoveHullData(PhysicsShapesData data, int hullDataId)
		{
		}

		public static void Clear(PhysicsShapesData data)
		{
		}

		public static void GetShapeLocalTransform(PhysicsShapesData data, ShapeType type, int id, out Vector3 shapeLocalPosition, out Quaternion shapeLocalOrientation)
		{
			shapeLocalPosition = default(Vector3);
			shapeLocalOrientation = default(Quaternion);
		}

		private static void GetShapeLocalTransform<T>(PhysicsShapeLinkedListData<T> data, PhysicsLinkedListData<PhysicsShapeLocalTransformData> localTransforms, int id, out Vector3 shapePosition, out Quaternion shapeOrientation) where T : struct
		{
			shapePosition = default(Vector3);
			shapeOrientation = default(Quaternion);
		}

		public static void GetShapeTransform(PhysicsShapesData data, ShapeType type, int id, [In][IsReadOnly] ref Vector3 bodyPosition, [In][IsReadOnly] ref Quaternion bodyOrientation, out Vector3 shapePosition, out Quaternion shapeOrientation)
		{
			shapePosition = default(Vector3);
			shapeOrientation = default(Quaternion);
		}

		public static void GetShapeTransformAndAABB(PhysicsShapesData data, ShapeType type, int id, [In][IsReadOnly] ref Vector3 bodyPosition, [In][IsReadOnly] ref Quaternion bodyOrientation, out Vector3 shapePosition, out Quaternion shapeOrientation, out AABB aabb)
		{
			shapePosition = default(Vector3);
			shapeOrientation = default(Quaternion);
			aabb = default(AABB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void GetPlayerShapeAABB([In][IsReadOnly] ref PlayerShapeData data, [In][IsReadOnly] ref Vector3 position, out AABB aabb)
		{
			aabb = default(AABB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void GetSphereShapeAABB([In][IsReadOnly] ref SphereShapeData data, [In][IsReadOnly] ref Vector3 position, out AABB aabb)
		{
			aabb = default(AABB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void GetBoxShapeAABB([In][IsReadOnly] ref BoxShapeData data, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, out AABB aabb)
		{
			aabb = default(AABB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void GetRoundedBoxShapeAABB([In][IsReadOnly] ref RoundedBoxShapeData data, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, out AABB aabb)
		{
			aabb = default(AABB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void GetTriangleShapeAABB([In][IsReadOnly] ref TriangleShapeData data, out AABB aabb)
		{
			aabb = default(AABB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void GetCapsuleShapeAABB([In][IsReadOnly] ref CapsuleShapeData data, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, out AABB aabb)
		{
			aabb = default(AABB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void GetHullShapeAABB([In][IsReadOnly] ref RuntimeHullShapeData data, PhysicsLinkedListData<HullShapeData> hullData, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, out AABB aabb)
		{
			aabb = default(AABB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void GetTerrainAABB([In][IsReadOnly] ref TerrainShapeData data, [In][IsReadOnly] ref Vector3 position, out AABB aabb)
		{
			aabb = default(AABB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void GetCompoundAABB([In][IsReadOnly] ref CompoundShapeData data, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, out AABB aabb)
		{
			aabb = default(AABB);
		}

		public static OBB GetShapeOBB(PhysicsShapesData data, ShapeType type, int id, [In][IsReadOnly] ref Vector3 bodyPosition, [In][IsReadOnly] ref Quaternion bodyOrientation)
		{
			return default(OBB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static OBB GetPlayerShapeOBB([In][IsReadOnly] ref PlayerShapeData data, [In][IsReadOnly] ref Vector3 position)
		{
			return default(OBB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static OBB GetSphereShapeOBB([In][IsReadOnly] ref SphereShapeData data, [In][IsReadOnly] ref Vector3 position)
		{
			return default(OBB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static OBB GetBoxShapeOBB([In][IsReadOnly] ref BoxShapeData data, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
			return default(OBB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static OBB GetRoundedBoxShapeOBB([In][IsReadOnly] ref RoundedBoxShapeData data, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
			return default(OBB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static OBB GetTriangleShapeOBB([In][IsReadOnly] ref TriangleShapeData data)
		{
			return default(OBB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static OBB GetCapsuleShapeOBB([In][IsReadOnly] ref CapsuleShapeData data, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
			return default(OBB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static OBB GetHullShapeOBB([In][IsReadOnly] ref RuntimeHullShapeData data, PhysicsLinkedListData<HullShapeData> hullData, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
			return default(OBB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static OBB GetTerrainOBB([In][IsReadOnly] ref TerrainShapeData data, [In][IsReadOnly] ref Vector3 position)
		{
			return default(OBB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static OBB GetCompoundOBB([In][IsReadOnly] ref CompoundShapeData data, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
			return default(OBB);
		}

		private static void GetShapeTransform<T>(PhysicsShapeLinkedListData<T> data, PhysicsLinkedListData<PhysicsShapeLocalTransformData> localTransforms, int id, [In][IsReadOnly] ref Vector3 bodyPosition, [In][IsReadOnly] ref Quaternion bodyOrientation, out Vector3 shapePosition, out Quaternion shapeOrientation) where T : struct
		{
			shapePosition = default(Vector3);
			shapeOrientation = default(Quaternion);
		}

		public static float GetVolume(PhysicsShapesData data, ShapeType type, int id)
		{
			return 0f;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static float GetBoxShapeVolume([In][IsReadOnly] ref BoxShapeData data)
		{
			return 0f;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static float GetRoundedBoxShapeVolume([In][IsReadOnly] ref RoundedBoxShapeData data)
		{
			return 0f;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static float GetHullShapeVolume([In][IsReadOnly] ref RuntimeHullShapeData data, PhysicsLinkedListData<HullShapeData> hullData)
		{
			return 0f;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static float GetCompoundShapeVolume([In][IsReadOnly] ref CompoundShapeData data)
		{
			return 0f;
		}
	}
}

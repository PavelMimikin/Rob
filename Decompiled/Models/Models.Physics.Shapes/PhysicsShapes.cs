using System.Numerics;
using System.Runtime.CompilerServices;
using Models.MathUtils;
using Models.Physics.Collections.Data;
using Models.Physics.Shapes.Compound;
using Models.Physics.Shapes.Data;
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.Types;

namespace Models.Physics.Shapes;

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

	public static int AddPlayerShape(PhysicsShapesData data, float length, float radius, in Vector3 localPosition, byte surfaceType, int hitType, float restitution, float friction)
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

	public static int AddSphereShape(PhysicsShapesData data, float radius, in Vector3 localPosition, byte surfaceType, int hitType, float restitution, float friction)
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

	public static int AddBoxShape(PhysicsShapesData data, float width, float height, float length, in Vector3 localPosition, in Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction)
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

	public static int AddRoundedBoxShape(PhysicsShapesData data, float width, float height, float length, float roundRadius, in Vector3 localPosition, in Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction)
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

	public static int AddTriangleShape(PhysicsShapesData data, in Vector3 worldPositionA, in Vector3 worldPositionB, in Vector3 worldPositionC, byte surfaceType, int hitType, float restitution, float friction)
	{
		return 0;
	}

	public static int AddCapsuleShape(PhysicsShapesData data, float length, float radius, in Vector3 localPosition, in Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction)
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

	public static int AddHullShape(PhysicsShapesData data, int hullDataId, in Vector3 localPosition, in Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction)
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

	private static int AddLocalTransform(PhysicsShapesData data, in Vector3 position, in Quaternion orientation)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int AddHullData(PhysicsShapesData data, in HullShapeData hullData)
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
	public static void ChangeTriangleShape(ref TriangleShapeData triangleShape, in Vector3 worldPositionA, in Vector3 worldPositionB, in Vector3 worldPositionC)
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
		shapeLocalPosition = default;
		shapeLocalOrientation = default;
	}

	private static void GetShapeLocalTransform<T>(PhysicsShapeLinkedListData<T> data, PhysicsLinkedListData<PhysicsShapeLocalTransformData> localTransforms, int id, out Vector3 shapePosition, out Quaternion shapeOrientation) where T : struct
	{
		shapePosition = default;
		shapeOrientation = default;
	}

	public static void GetShapeTransform(PhysicsShapesData data, ShapeType type, int id, in Vector3 bodyPosition, in Quaternion bodyOrientation, out Vector3 shapePosition, out Quaternion shapeOrientation)
	{
		shapePosition = default;
		shapeOrientation = default;
	}

	public static void GetShapeTransformAndAABB(PhysicsShapesData data, ShapeType type, int id, in Vector3 bodyPosition, in Quaternion bodyOrientation, out Vector3 shapePosition, out Quaternion shapeOrientation, out AABB aabb)
	{
		shapePosition = default;
		shapeOrientation = default;
		aabb = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void GetPlayerShapeAABB(in PlayerShapeData data, in Vector3 position, out AABB aabb)
	{
		aabb = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void GetSphereShapeAABB(in SphereShapeData data, in Vector3 position, out AABB aabb)
	{
		aabb = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void GetBoxShapeAABB(in BoxShapeData data, in Vector3 position, in Quaternion orientation, out AABB aabb)
	{
		aabb = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void GetRoundedBoxShapeAABB(in RoundedBoxShapeData data, in Vector3 position, in Quaternion orientation, out AABB aabb)
	{
		aabb = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void GetTriangleShapeAABB(in TriangleShapeData data, out AABB aabb)
	{
		aabb = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void GetCapsuleShapeAABB(in CapsuleShapeData data, in Vector3 position, in Quaternion orientation, out AABB aabb)
	{
		aabb = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void GetHullShapeAABB(in RuntimeHullShapeData data, PhysicsLinkedListData<HullShapeData> hullData, in Vector3 position, in Quaternion orientation, out AABB aabb)
	{
		aabb = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void GetTerrainAABB(in TerrainShapeData data, in Vector3 position, out AABB aabb)
	{
		aabb = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void GetCompoundAABB(in CompoundShapeData data, in Vector3 position, in Quaternion orientation, out AABB aabb)
	{
		aabb = default;
	}

	public static OBB GetShapeOBB(PhysicsShapesData data, ShapeType type, int id, in Vector3 bodyPosition, in Quaternion bodyOrientation)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static OBB GetPlayerShapeOBB(in PlayerShapeData data, in Vector3 position)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static OBB GetSphereShapeOBB(in SphereShapeData data, in Vector3 position)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static OBB GetBoxShapeOBB(in BoxShapeData data, in Vector3 position, in Quaternion orientation)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static OBB GetRoundedBoxShapeOBB(in RoundedBoxShapeData data, in Vector3 position, in Quaternion orientation)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static OBB GetTriangleShapeOBB(in TriangleShapeData data)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static OBB GetCapsuleShapeOBB(in CapsuleShapeData data, in Vector3 position, in Quaternion orientation)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static OBB GetHullShapeOBB(in RuntimeHullShapeData data, PhysicsLinkedListData<HullShapeData> hullData, in Vector3 position, in Quaternion orientation)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static OBB GetTerrainOBB(in TerrainShapeData data, in Vector3 position)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static OBB GetCompoundOBB(in CompoundShapeData data, in Vector3 position, in Quaternion orientation)
	{
		return default;
	}

	private static void GetShapeTransform<T>(PhysicsShapeLinkedListData<T> data, PhysicsLinkedListData<PhysicsShapeLocalTransformData> localTransforms, int id, in Vector3 bodyPosition, in Quaternion bodyOrientation, out Vector3 shapePosition, out Quaternion shapeOrientation) where T : struct
	{
		shapePosition = default;
		shapeOrientation = default;
	}

	public static float GetVolume(PhysicsShapesData data, ShapeType type, int id)
	{
		return 0f;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static float GetBoxShapeVolume(in BoxShapeData data)
	{
		return 0f;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static float GetRoundedBoxShapeVolume(in RoundedBoxShapeData data)
	{
		return 0f;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static float GetHullShapeVolume(in RuntimeHullShapeData data, PhysicsLinkedListData<HullShapeData> hullData)
	{
		return 0f;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static float GetCompoundShapeVolume(in CompoundShapeData data)
	{
		return 0f;
	}
}

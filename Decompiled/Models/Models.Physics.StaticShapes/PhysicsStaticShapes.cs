using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.MathUtils;
using Models.Physics.Collections.Data;
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.StaticShapes.Data;
using Models.Physics.Types;

namespace Models.Physics.StaticShapes;

public static class PhysicsStaticShapes
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PhysicsStaticShapesData BuildData(int boxCapacity, int triangleCapacity, int capsuleCapacity, int hullCapacity, int hullDataCapacity)
	{
		return null;
	}

	public static int AddBox(PhysicsStaticShapesData data, float width, float height, float length, in Vector3 worldPosition, in Quaternion worldOrientation, byte surfaceType, int hitType, float restitution, float friction)
	{
		return 0;
	}

	public static int AddTriangle(PhysicsStaticShapesData data, in Vector3 worldPositionA, in Vector3 worldPositionB, in Vector3 worldPositionC, byte surfaceType, int hitType, float restitution, float friction)
	{
		return 0;
	}

	public static int AddCapsule(PhysicsStaticShapesData data, float length, float radius, in Vector3 worldPosition, in Quaternion worldOrientation, byte surfaceType, int hitType, float restitution, float friction)
	{
		return 0;
	}

	public static int AddHull(PhysicsStaticShapesData data, int hullDataId, in Vector3 worldPosition, in Quaternion worldOrientation, byte surfaceType, int hitType, float restitution, float friction)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int AddHullData(PhysicsStaticShapesData data, in HullShapeData hullData)
	{
		return 0;
	}

	public static void RemoveShapeUnsafe(PhysicsStaticShapesData data, StaticShapeType type, int id)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void RemoveShape<T>(PhysicsLinkedListData<T> list, int id) where T : struct
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void RemoveHullData(PhysicsStaticShapesData data, int hullDataId)
	{
	}

	public static void Clear(PhysicsStaticShapesData data)
	{
	}

	public static AABB GetAABB(PhysicsStaticShapesData data, StaticShapeType type, int id)
	{
		return default;
	}

	private static AABB GetBoxAABB(in StaticBoxShapeData data)
	{
		return default;
	}

	private static AABB GetTriangleAABB(in StaticTriangleShapeData data)
	{
		return default;
	}

	private static AABB GetCapsuleAABB(in StaticCapsuleShapeData data)
	{
		return default;
	}

	private static AABB GetHullAABB(in StaticHullShapeData data, PhysicsLinkedListData<HullShapeData> hullData)
	{
		return default;
	}

	public static OBB GetOBB(PhysicsStaticShapesData data, StaticShapeType type, int id)
	{
		return default;
	}

	private static OBB GetBoxOBB(in StaticBoxShapeData data)
	{
		return default;
	}

	private static OBB GetTriangleOBB(in StaticTriangleShapeData data)
	{
		return default;
	}

	private static OBB GetCapsuleOBB(in StaticCapsuleShapeData data)
	{
		return default;
	}

	private static OBB GetHullOBB(in StaticHullShapeData data, PhysicsLinkedListData<HullShapeData> hullData)
	{
		return default;
	}

	public static void CalculateTransformMatrix(PhysicsStaticShapesData data, StaticShapeType type, int id, Span<float> transformMatrixResult)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void CalculateBoxTransformMatrix(in StaticBoxShapeData data, Span<float> transformMatrixResult)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void CalculateTriangleTransformMatrix(in StaticTriangleShapeData data, Span<float> transformMatrixResult)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void CalculateCapsuleTransformMatrix(in StaticCapsuleShapeData data, Span<float> transformMatrixResult)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void CalculateHullTransformMatrix(in StaticHullShapeData data, Span<float> transformMatrixResult)
	{
	}

	public static void GetShapeTransform(PhysicsStaticShapesData data, StaticShapeType type, int id, out Vector3 shapePosition, out Quaternion shapeOrientation)
	{
		shapePosition = default;
		shapeOrientation = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void GetBoxTransform(in StaticBoxShapeData data, out Vector3 shapePosition, out Quaternion shapeOrientation)
	{
		shapePosition = default;
		shapeOrientation = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void GetTriangleTransform(in StaticTriangleShapeData data, out Vector3 shapePosition, out Quaternion shapeOrientation)
	{
		shapePosition = default;
		shapeOrientation = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void GetCapsuleTransform(in StaticCapsuleShapeData data, out Vector3 shapePosition, out Quaternion shapeOrientation)
	{
		shapePosition = default;
		shapeOrientation = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void GetHullTransform(in StaticHullShapeData data, out Vector3 shapePosition, out Quaternion shapeOrientation)
	{
		shapePosition = default;
		shapeOrientation = default;
	}
}

using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils;
using Models.Physics.Collections.Data;
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.StaticShapes.Data;
using Models.Physics.Types;

namespace Models.Physics.StaticShapes
{
	public static class PhysicsStaticShapes
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsStaticShapesData BuildData(int boxCapacity, int triangleCapacity, int capsuleCapacity, int hullCapacity, int hullDataCapacity)
		{
			return null;
		}

		public static int AddBox(PhysicsStaticShapesData data, float width, float height, float length, [In][IsReadOnly] ref Vector3 worldPosition, [In][IsReadOnly] ref Quaternion worldOrientation, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public static int AddTriangle(PhysicsStaticShapesData data, [In][IsReadOnly] ref Vector3 worldPositionA, [In][IsReadOnly] ref Vector3 worldPositionB, [In][IsReadOnly] ref Vector3 worldPositionC, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public static int AddCapsule(PhysicsStaticShapesData data, float length, float radius, [In][IsReadOnly] ref Vector3 worldPosition, [In][IsReadOnly] ref Quaternion worldOrientation, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public static int AddHull(PhysicsStaticShapesData data, int hullDataId, [In][IsReadOnly] ref Vector3 worldPosition, [In][IsReadOnly] ref Quaternion worldOrientation, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddHullData(PhysicsStaticShapesData data, [In][IsReadOnly] ref HullShapeData hullData)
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
			return default(AABB);
		}

		private static AABB GetBoxAABB([In][IsReadOnly] ref StaticBoxShapeData data)
		{
			return default(AABB);
		}

		private static AABB GetTriangleAABB([In][IsReadOnly] ref StaticTriangleShapeData data)
		{
			return default(AABB);
		}

		private static AABB GetCapsuleAABB([In][IsReadOnly] ref StaticCapsuleShapeData data)
		{
			return default(AABB);
		}

		private static AABB GetHullAABB([In][IsReadOnly] ref StaticHullShapeData data, PhysicsLinkedListData<HullShapeData> hullData)
		{
			return default(AABB);
		}

		public static OBB GetOBB(PhysicsStaticShapesData data, StaticShapeType type, int id)
		{
			return default(OBB);
		}

		private static OBB GetBoxOBB([In][IsReadOnly] ref StaticBoxShapeData data)
		{
			return default(OBB);
		}

		private static OBB GetTriangleOBB([In][IsReadOnly] ref StaticTriangleShapeData data)
		{
			return default(OBB);
		}

		private static OBB GetCapsuleOBB([In][IsReadOnly] ref StaticCapsuleShapeData data)
		{
			return default(OBB);
		}

		private static OBB GetHullOBB([In][IsReadOnly] ref StaticHullShapeData data, PhysicsLinkedListData<HullShapeData> hullData)
		{
			return default(OBB);
		}

		public static void CalculateTransformMatrix(PhysicsStaticShapesData data, StaticShapeType type, int id, Span<float> transformMatrixResult)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void CalculateBoxTransformMatrix([In][IsReadOnly] ref StaticBoxShapeData data, Span<float> transformMatrixResult)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void CalculateTriangleTransformMatrix([In][IsReadOnly] ref StaticTriangleShapeData data, Span<float> transformMatrixResult)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void CalculateCapsuleTransformMatrix([In][IsReadOnly] ref StaticCapsuleShapeData data, Span<float> transformMatrixResult)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void CalculateHullTransformMatrix([In][IsReadOnly] ref StaticHullShapeData data, Span<float> transformMatrixResult)
		{
		}

		public static void GetShapeTransform(PhysicsStaticShapesData data, StaticShapeType type, int id, out Vector3 shapePosition, out Quaternion shapeOrientation)
		{
			shapePosition = default(Vector3);
			shapeOrientation = default(Quaternion);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void GetBoxTransform([In][IsReadOnly] ref StaticBoxShapeData data, out Vector3 shapePosition, out Quaternion shapeOrientation)
		{
			shapePosition = default(Vector3);
			shapeOrientation = default(Quaternion);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void GetTriangleTransform([In][IsReadOnly] ref StaticTriangleShapeData data, out Vector3 shapePosition, out Quaternion shapeOrientation)
		{
			shapePosition = default(Vector3);
			shapeOrientation = default(Quaternion);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void GetCapsuleTransform([In][IsReadOnly] ref StaticCapsuleShapeData data, out Vector3 shapePosition, out Quaternion shapeOrientation)
		{
			shapePosition = default(Vector3);
			shapeOrientation = default(Quaternion);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void GetHullTransform([In][IsReadOnly] ref StaticHullShapeData data, out Vector3 shapePosition, out Quaternion shapeOrientation)
		{
			shapePosition = default(Vector3);
			shapeOrientation = default(Quaternion);
		}
	}
}

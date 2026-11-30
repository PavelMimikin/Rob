using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.InitSteps;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;
using Models.Physics.Types;
using Models.References.Colliders;
using Models.Utils.Data.Colliders;

namespace Models.Utils.Extensions
{
	public static class ColliderExtensions
	{
		private static readonly CollidersIdData _mockCollidersIdData;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void AddBoxShape(PhysicsSceneModel physicsSceneModel, PhysicsRuntimeLayerType layerType, [In][IsReadOnly] ref BoxColliderDescription box, Span<float> parentTransform, [In][IsReadOnly] ref Quaternion parentOrientation, out Vector3 worldPosition, out Quaternion worldOrientation, out ShapeType shapeType, out int shapeId)
		{
			worldPosition = default(Vector3);
			worldOrientation = default(Quaternion);
			shapeType = default(ShapeType);
			shapeId = default(int);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void AddTriangleShape(PhysicsSceneModel physicsSceneModel, PhysicsRuntimeLayerType layerType, [In][IsReadOnly] ref TriangleColliderDescription triangle, Span<float> parentTransform, out Vector3 worldPosition, out Quaternion worldOrientation, out ShapeType shapeType, out int shapeId)
		{
			worldPosition = default(Vector3);
			worldOrientation = default(Quaternion);
			shapeType = default(ShapeType);
			shapeId = default(int);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void AddCapsuleShape(PhysicsSceneModel physicsSceneModel, PhysicsRuntimeLayerType layerType, [In][IsReadOnly] ref CapsuleColliderDescription capsule, Span<float> parentTransform, [In][IsReadOnly] ref Quaternion parentOrientation, out Vector3 worldPosition, out Quaternion worldOrientation, out ShapeType shapeType, out int shapeId)
		{
			worldPosition = default(Vector3);
			worldOrientation = default(Quaternion);
			shapeType = default(ShapeType);
			shapeId = default(int);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void AddHullShape(PhysicsSceneModel physicsSceneModel, PhysicsRuntimeLayerType layerType, [In][IsReadOnly] ref HullColliderDescription hull, int hullDataId, Span<float> parentTransform, [In][IsReadOnly] ref Quaternion parentOrientation, out Vector3 worldPosition, out Quaternion worldOrientation, out ShapeType shapeType, out int shapeId)
		{
			worldPosition = default(Vector3);
			worldOrientation = default(Quaternion);
			shapeType = default(ShapeType);
			shapeId = default(int);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsBodyId CreateBoxStaticCollider(PhysicsSceneModel physicsSceneModel, [In][IsReadOnly] ref BoxColliderDescription box, Span<float> parentTransform, [In][IsReadOnly] ref Quaternion parentOrientation)
		{
			return default(PhysicsBodyId);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsBodyId CreateBoxKinematicCollider(PhysicsSceneModel physicsSceneModel, [In][IsReadOnly] ref BoxColliderDescription box, Span<float> parentTransform, [In][IsReadOnly] ref Quaternion parentOrientation)
		{
			return default(PhysicsBodyId);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsBodyId CreateTriangleStaticCollider(PhysicsSceneModel physicsSceneModel, [In][IsReadOnly] ref TriangleColliderDescription triangle, Span<float> parentTransform)
		{
			return default(PhysicsBodyId);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsBodyId CreateTriangleKinematicCollider(PhysicsSceneModel physicsSceneModel, [In][IsReadOnly] ref TriangleColliderDescription triangle, Span<float> parentTransform)
		{
			return default(PhysicsBodyId);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsBodyId CreateCapsuleStaticCollider(PhysicsSceneModel physicsSceneModel, [In][IsReadOnly] ref CapsuleColliderDescription capsule, Span<float> parentTransform, [In][IsReadOnly] ref Quaternion parentOrientation)
		{
			return default(PhysicsBodyId);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsBodyId CreateCapsuleKinematicCollider(PhysicsSceneModel physicsSceneModel, [In][IsReadOnly] ref CapsuleColliderDescription capsule, Span<float> parentTransform, [In][IsReadOnly] ref Quaternion parentOrientation)
		{
			return default(PhysicsBodyId);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsBodyId CreateHullStaticCollider(PhysicsSceneModel physicsSceneModel, [In][IsReadOnly] ref HullColliderDescription hull, int hullDataId, Span<float> parentTransform, [In][IsReadOnly] ref Quaternion parentOrientation)
		{
			return default(PhysicsBodyId);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PhysicsBodyId CreateHullKinematicCollider(PhysicsSceneModel physicsSceneModel, [In][IsReadOnly] ref HullColliderDescription hull, int hullDataId, Span<float> parentTransform, [In][IsReadOnly] ref Quaternion parentOrientation)
		{
			return default(PhysicsBodyId);
		}

		public static void CreateStaticColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, [In][IsReadOnly] ref Vector3 parentPosition, [In][IsReadOnly] ref Quaternion parentOrientation, CollidersIdData collidersIdData)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CreateAwakeStaticColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, [In][IsReadOnly] ref Vector3 parentPosition, [In][IsReadOnly] ref Quaternion parentOrientation, CollidersIdData collidersIdData)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CreateStaticColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, [In][IsReadOnly] ref Vector3 parentPosition, [In][IsReadOnly] ref Quaternion parentOrientation)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CreateAwakeStaticColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, [In][IsReadOnly] ref Vector3 parentPosition, [In][IsReadOnly] ref Quaternion parentOrientation)
		{
		}

		public static void CreateKinematicColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, [In][IsReadOnly] ref Vector3 parentPosition, [In][IsReadOnly] ref Quaternion parentOrientation, CollidersIdData collidersIdData)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CreateAwakeKinematicColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, [In][IsReadOnly] ref Vector3 parentPosition, [In][IsReadOnly] ref Quaternion parentOrientation, CollidersIdData collidersIdData)
		{
		}

		public static void CreateBoxStaticColliders(PhysicsSceneModel physicsSceneModel, ReadOnlySpan<BoxColliderDescription> boxes, [In][IsReadOnly] ref Vector3 parentPosition, [In][IsReadOnly] ref Quaternion parentOrientation, List<PhysicsBodyId> bodyIds)
		{
		}

		public static void CreateBoxStaticCollider(PhysicsSceneModel physicsSceneModel, [In][IsReadOnly] ref BoxColliderDescription box, [In][IsReadOnly] ref Vector3 parentPosition, [In][IsReadOnly] ref Quaternion parentOrientation, List<PhysicsBodyId> bodyIds)
		{
		}

		private static void AwakeBodies(PhysicsSceneModel physicsSceneModel, CollidersIdData collidersIdData)
		{
		}

		public static void CreateStaticCollidersWithInitSteps(InitStepsModel initStepsModel, int groupSize, int groupScore, PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, Vector3 parentPosition, Quaternion parentOrientation, CollidersIdData collidersIdData)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void DestroyColliders(PhysicsSceneModel physicsSceneModel, List<PhysicsBodyId> bodyIds)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void DestroyStaticColliders(PhysicsSceneModel physicsSceneModel, CollidersIdData collidersIdData)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void DestroyKinematicColliders(PhysicsSceneModel physicsSceneModel, CollidersIdData collidersIdData)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void DestroyColliders(PhysicsSceneModel physicsSceneModel, CollidersIdData collidersIdData, PhysicsRuntimeLayerType layerType)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void WarpBox(PhysicsSceneModel physicsSceneModel, [In][IsReadOnly] ref BoxColliderDescription box, PhysicsBodyId bodyId, Span<float> parentTransform, [In][IsReadOnly] ref Quaternion parentOrientation)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void WarpTriangle(PhysicsSceneModel physicsSceneModel, [In][IsReadOnly] ref TriangleColliderDescription triangle, PhysicsBodyId bodyId, Span<float> parentTransform)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void WarpCapsule(PhysicsSceneModel physicsSceneModel, [In][IsReadOnly] ref CapsuleColliderDescription capsule, PhysicsBodyId bodyId, Span<float> parentTransform, [In][IsReadOnly] ref Quaternion parentOrientation)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void WarpHull(PhysicsSceneModel physicsSceneModel, [In][IsReadOnly] ref HullColliderDescription hull, PhysicsBodyId bodyId, Span<float> parentTransform, [In][IsReadOnly] ref Quaternion parentOrientation)
		{
		}

		public static void WarpColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, CollidersIdData collidersIdData, [In][IsReadOnly] ref Vector3 parentPosition, [In][IsReadOnly] ref Quaternion parentOrientation)
		{
		}

		private static void UpdateIdDataCapacity(CollidersDescription colliders, CollidersIdData collidersIdData)
		{
		}

		private static void UpdateIdDataArrayCapacity<T>(ref T[] array, int requiredSize)
		{
		}

		private static void ClearCollidersDataIds(CollidersIdData collidersIdData)
		{
		}

		public static void DisposeCollidersDescription(CollidersDescription colliders)
		{
		}

		public static void AddBodyTypeToColliders(PhysicsSceneModel physicsSceneModel, CollidersIdData collidersIdData, int bodyType)
		{
		}
	}
}

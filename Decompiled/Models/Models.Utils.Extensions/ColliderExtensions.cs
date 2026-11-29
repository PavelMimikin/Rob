using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Models.InitSteps;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;
using Models.Physics.Types;
using Models.References.Colliders;
using Models.Utils.Data.Colliders;

namespace Models.Utils.Extensions;

public static class ColliderExtensions
{
	private static readonly CollidersIdData _mockCollidersIdData;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void AddBoxShape(PhysicsSceneModel physicsSceneModel, PhysicsRuntimeLayerType layerType, in BoxColliderDescription box, Span<float> parentTransform, in Quaternion parentOrientation, out Vector3 worldPosition, out Quaternion worldOrientation, out ShapeType shapeType, out int shapeId)
	{
		worldPosition = default;
		worldOrientation = default;
		shapeType = default;
		shapeId = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void AddTriangleShape(PhysicsSceneModel physicsSceneModel, PhysicsRuntimeLayerType layerType, in TriangleColliderDescription triangle, Span<float> parentTransform, out Vector3 worldPosition, out Quaternion worldOrientation, out ShapeType shapeType, out int shapeId)
	{
		worldPosition = default;
		worldOrientation = default;
		shapeType = default;
		shapeId = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void AddCapsuleShape(PhysicsSceneModel physicsSceneModel, PhysicsRuntimeLayerType layerType, in CapsuleColliderDescription capsule, Span<float> parentTransform, in Quaternion parentOrientation, out Vector3 worldPosition, out Quaternion worldOrientation, out ShapeType shapeType, out int shapeId)
	{
		worldPosition = default;
		worldOrientation = default;
		shapeType = default;
		shapeId = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void AddHullShape(PhysicsSceneModel physicsSceneModel, PhysicsRuntimeLayerType layerType, in HullColliderDescription hull, int hullDataId, Span<float> parentTransform, in Quaternion parentOrientation, out Vector3 worldPosition, out Quaternion worldOrientation, out ShapeType shapeType, out int shapeId)
	{
		worldPosition = default;
		worldOrientation = default;
		shapeType = default;
		shapeId = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PhysicsBodyId CreateBoxStaticCollider(PhysicsSceneModel physicsSceneModel, in BoxColliderDescription box, Span<float> parentTransform, in Quaternion parentOrientation)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PhysicsBodyId CreateBoxKinematicCollider(PhysicsSceneModel physicsSceneModel, in BoxColliderDescription box, Span<float> parentTransform, in Quaternion parentOrientation)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PhysicsBodyId CreateTriangleStaticCollider(PhysicsSceneModel physicsSceneModel, in TriangleColliderDescription triangle, Span<float> parentTransform)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PhysicsBodyId CreateTriangleKinematicCollider(PhysicsSceneModel physicsSceneModel, in TriangleColliderDescription triangle, Span<float> parentTransform)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PhysicsBodyId CreateCapsuleStaticCollider(PhysicsSceneModel physicsSceneModel, in CapsuleColliderDescription capsule, Span<float> parentTransform, in Quaternion parentOrientation)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PhysicsBodyId CreateCapsuleKinematicCollider(PhysicsSceneModel physicsSceneModel, in CapsuleColliderDescription capsule, Span<float> parentTransform, in Quaternion parentOrientation)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PhysicsBodyId CreateHullStaticCollider(PhysicsSceneModel physicsSceneModel, in HullColliderDescription hull, int hullDataId, Span<float> parentTransform, in Quaternion parentOrientation)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PhysicsBodyId CreateHullKinematicCollider(PhysicsSceneModel physicsSceneModel, in HullColliderDescription hull, int hullDataId, Span<float> parentTransform, in Quaternion parentOrientation)
	{
		return default;
	}

	public static void CreateStaticColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, in Vector3 parentPosition, in Quaternion parentOrientation, CollidersIdData collidersIdData)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CreateAwakeStaticColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, in Vector3 parentPosition, in Quaternion parentOrientation, CollidersIdData collidersIdData)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CreateStaticColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, in Vector3 parentPosition, in Quaternion parentOrientation)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CreateAwakeStaticColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, in Vector3 parentPosition, in Quaternion parentOrientation)
	{
	}

	public static void CreateKinematicColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, in Vector3 parentPosition, in Quaternion parentOrientation, CollidersIdData collidersIdData)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CreateAwakeKinematicColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, in Vector3 parentPosition, in Quaternion parentOrientation, CollidersIdData collidersIdData)
	{
	}

	public static void CreateBoxStaticColliders(PhysicsSceneModel physicsSceneModel, ReadOnlySpan<BoxColliderDescription> boxes, in Vector3 parentPosition, in Quaternion parentOrientation, List<PhysicsBodyId> bodyIds)
	{
	}

	public static void CreateBoxStaticCollider(PhysicsSceneModel physicsSceneModel, in BoxColliderDescription box, in Vector3 parentPosition, in Quaternion parentOrientation, List<PhysicsBodyId> bodyIds)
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
	private static void WarpBox(PhysicsSceneModel physicsSceneModel, in BoxColliderDescription box, PhysicsBodyId bodyId, Span<float> parentTransform, in Quaternion parentOrientation)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void WarpTriangle(PhysicsSceneModel physicsSceneModel, in TriangleColliderDescription triangle, PhysicsBodyId bodyId, Span<float> parentTransform)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void WarpCapsule(PhysicsSceneModel physicsSceneModel, in CapsuleColliderDescription capsule, PhysicsBodyId bodyId, Span<float> parentTransform, in Quaternion parentOrientation)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void WarpHull(PhysicsSceneModel physicsSceneModel, in HullColliderDescription hull, PhysicsBodyId bodyId, Span<float> parentTransform, in Quaternion parentOrientation)
	{
	}

	public static void WarpColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, CollidersIdData collidersIdData, in Vector3 parentPosition, in Quaternion parentOrientation)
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

using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils;
using Models.Physics.BroadPhase.BroadPhaseCallbacks;
using Models.Physics.Manifolds.Data;
using Models.Physics.NarrowPhase.NarrowPhaseCallbacks;
using Models.Physics.PhysicsBodies;
using Models.Physics.PhysicsOverlaps;
using Models.Physics.PhysicsRaycaster;
using Models.Physics.Scene;
using Models.Physics.Shapes.Compound;
using Models.Physics.Shapes.Data;
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.StaticShapes.Data;
using Models.Physics.Types;
using Models.Physics.Utils;
using Models.References.Physics;

namespace Models.Models.PhysicsScene
{
	public class PhysicsSceneModel
	{
		private PhysicsData _data;

		private PhysicsSceneSettingsDescription _settings;

		private IPhysicsScene _scene;

		private IPhysicsRaycaster _raycaster;

		private IPhysicsOverlaps _overlaps;

		private PhysicsStaticShapesData _bakedStaticShapesData;

		private PhysicsShapesData _runtimeStaticShapesData;

		private PhysicsShapesData _runtimeDynamicShapesData;

		private int _physicsTicksCountPerGameTick;

		public PhysicsData Data
		{
			get
			{
				return null;
			}
		}

		public PhysicsSceneSettingsDescription Settings
		{
			get
			{
				return null;
			}
		}

		public void InitializeScene(PhysicsData data, PhysicsSceneContext context, PhysicsSceneSettingsDescription settings, int physicsTicksCountPerGameTick)
		{
		}

		public void FreeScene()
		{
		}

		public int AddStaticBoxShape(float width, float height, float length, [In][IsReadOnly] ref Vector3 worldPosition, [In][IsReadOnly] ref Quaternion worldOrientation, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public int AddStaticTriangleShape([In][IsReadOnly] ref Vector3 worldPositionA, [In][IsReadOnly] ref Vector3 worldPositionB, [In][IsReadOnly] ref Vector3 worldPositionC, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public int AddStaticCapsuleShape(float length, float radius, [In][IsReadOnly] ref Vector3 worldPosition, [In][IsReadOnly] ref Quaternion worldOrientation, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public int AddStaticHullShape(int hullDataId, [In][IsReadOnly] ref Vector3 worldPosition, [In][IsReadOnly] ref Quaternion worldOrientation, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public int AddStaticHullData([In][IsReadOnly] ref HullShapeData hullData)
		{
			return 0;
		}

		public int AddPlayerShape(PhysicsRuntimeLayerType layerType, float length, float radius, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public int AddPlayerShape(PhysicsRuntimeLayerType layerType, float length, float radius, [In][IsReadOnly] ref Vector3 localPosition, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public int AddSphereShape(PhysicsRuntimeLayerType layerType, float radius, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public int AddSphereShape(PhysicsRuntimeLayerType layerType, float radius, [In][IsReadOnly] ref Vector3 localPosition, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public int AddBoxShape(PhysicsRuntimeLayerType layerType, float width, float height, float length, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public int AddBoxShape(PhysicsRuntimeLayerType layerType, float width, float height, float length, [In][IsReadOnly] ref Vector3 localPosition, [In][IsReadOnly] ref Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public int AddRoundedBoxShape(PhysicsRuntimeLayerType layerType, float width, float height, float length, float radius, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public int AddRoundedBoxShape(PhysicsRuntimeLayerType layerType, float width, float height, float length, float radius, [In][IsReadOnly] ref Vector3 localPosition, [In][IsReadOnly] ref Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public int AddTriangleShape(PhysicsRuntimeLayerType layerType, [In][IsReadOnly] ref Vector3 worldPositionA, [In][IsReadOnly] ref Vector3 worldPositionB, [In][IsReadOnly] ref Vector3 worldPositionC, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public int AddCapsuleShape(PhysicsRuntimeLayerType layerType, float length, float radius, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public int AddCapsuleShape(PhysicsRuntimeLayerType layerType, float length, float radius, [In][IsReadOnly] ref Vector3 localPosition, [In][IsReadOnly] ref Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public int AddHullShape(PhysicsRuntimeLayerType layerType, int hullDataId, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public int AddHullShape(PhysicsRuntimeLayerType layerType, int hullDataId, [In][IsReadOnly] ref Vector3 localPosition, [In][IsReadOnly] ref Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction)
		{
			return 0;
		}

		public int AddTerrainShape(PhysicsRuntimeLayerType layerType, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float thickness, float restitution, float friction, float[] heightData, float[] spatialTreeData, byte[] surfaceTypeData, byte[] runtimeSurfaceTypeData, float[] edgeAnglesData)
		{
			return 0;
		}

		public int AddCompoundShape(PhysicsRuntimeLayerType layerType, CompoundShape compoundShape)
		{
			return 0;
		}

		public int AddHullData(PhysicsRuntimeLayerType layerType, [In][IsReadOnly] ref HullShapeData hullData)
		{
			return 0;
		}

		public void ChangePlayerShape(ref PlayerShapeData playerShape, float length, float radius)
		{
		}

		public void ChangeSphereShape(ref SphereShapeData sphereShape, float radius)
		{
		}

		public void ChangeBoxShape(ref BoxShapeData boxShape, float width, float height, float length)
		{
		}

		public void ChangeRoundedBoxShape(ref RoundedBoxShapeData roundedBoxShape, float width, float height, float length, float radius)
		{
		}

		public void ChangeTriangleShape(ref TriangleShapeData triangleShape, [In][IsReadOnly] ref Vector3 worldPositionA, [In][IsReadOnly] ref Vector3 worldPositionB, [In][IsReadOnly] ref Vector3 worldPositionC)
		{
		}

		public void ChangeCapsuleShape(ref CapsuleShapeData capsuleShape, float length, float radius)
		{
		}

		public void RemoveShape(PhysicsRuntimeLayerType layerType, ShapeType type, int id)
		{
		}

		public void RemoveHullData(PhysicsRuntimeLayerType layerType, int hullDataId)
		{
		}

		public AABB GetAABB(PhysicsRuntimeLayerType layerType, ShapeType type, int id, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
			return default(AABB);
		}

		public float GetVolume(PhysicsRuntimeLayerType layerType, ShapeType type, int id)
		{
			return 0f;
		}

		public PhysicsShapesData GetRuntimeShapesData(PhysicsRuntimeLayerType layerType)
		{
			return null;
		}

		public int AddDistanceNormalConstraint(PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 positionOffset, [In][IsReadOnly] ref Vector3 planePoint, [In][IsReadOnly] ref Vector3 planeNormal, float distance, float errorCorrection)
		{
			return 0;
		}

		public void RemoveDistanceNormalConstraint(int id)
		{
		}

		public int AddLinearVelocityLimitationConstraint(PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 normal)
		{
			return 0;
		}

		public void RemoveLinearVelocityLimitationConstraint(int id)
		{
		}

		public int AddStaticContactConstraint(PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 worldOffsetA, [In][IsReadOnly] ref Vector3 worldNormalOnB, float error, float errorCorrection, float restitution)
		{
			return 0;
		}

		public void RemoveStaticContactConstraint(int id)
		{
		}

		public void InitializeBakedStaticTreeUnsafe(int nodesCount)
		{
		}

		public void CreateBakedStaticTreeLeafNodeUnsafe(int userType, StaticShapeType shapeType, int shapeId, int treeId, int parent)
		{
		}

		public void CreateBakedStaticTreeInternalNodeUnsafe(int treeId, int parent, int child1, int child2)
		{
		}

		public PhysicsBodyId CreateBakedStaticUnsafe(int userType, StaticShapeType shapeType, int shapeId)
		{
			return default(PhysicsBodyId);
		}

		public void FreeBakedStaticUnsafe(PhysicsBodyId bodyId)
		{
		}

		public PhysicsBodyId CreateStatic(int userType, [In][IsReadOnly] ref Vector3 position, ShapeType shapeType, int shapeId)
		{
			return default(PhysicsBodyId);
		}

		public PhysicsBodyId CreateStatic(int userType, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, ShapeType shapeType, int shapeId)
		{
			return default(PhysicsBodyId);
		}

		public PhysicsBodyId CreateKinematic(int userType, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, ShapeType shapeType, int shapeId)
		{
			return default(PhysicsBodyId);
		}

		public PhysicsBodyId CreateDynamic(int userType, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, ShapeType shapeType, int shapeId, float invMass)
		{
			return default(PhysicsBodyId);
		}

		public PhysicsBodyId CreateDynamic(int userType, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, ShapeType shapeType, int shapeId, float invMass, [In][IsReadOnly] ref Vector3 localInvICol0, [In][IsReadOnly] ref Vector3 localInvICol1, [In][IsReadOnly] ref Vector3 localInvICol2)
		{
			return default(PhysicsBodyId);
		}

		public PhysicsBodyId CreatePlayer([In][IsReadOnly] ref Vector3 position, int shapeId, float invMass)
		{
			return default(PhysicsBodyId);
		}

		public void Free(PhysicsBodyId bodyId)
		{
		}

		public void TickPrepare()
		{
		}

		public void TickContactsUpdate(IBroadPhaseCallback broadPhaseCallback, INarrowPhaseCallback narrowPhaseCallback)
		{
		}

		public void TickContactsSolve()
		{
		}

		public void ClearContactEvents()
		{
		}

		public bool IsHaveChangedBodiesForNextTick()
		{
			return false;
		}

		public void SetChangedBodiesForNextTick(ReadOnlySpan<PhysicsBodyId> changedBodies)
		{
		}

		public void Warp(PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
		}

		public bool IsEnabled(PhysicsBodyId bodyId)
		{
			return false;
		}

		public void SetEnabled(PhysicsBodyId bodyId, bool value)
		{
		}

		public bool IsSleeping(PhysicsBodyId bodyId)
		{
			return false;
		}

		public int GetSleepCounter(PhysicsBodyId bodyId)
		{
			return 0;
		}

		public void SetSleepCounter(PhysicsBodyId bodyId, int value)
		{
		}

		public void Awake(PhysicsBodyId bodyId)
		{
		}

		public void AwakeRuntimeBodyAllNotStaticContacts(PhysicsBodyId bodyId)
		{
		}

		public void ForceSleep(PhysicsBodyId bodyId)
		{
		}

		public void MarkChanged(PhysicsBodyId bodyId)
		{
		}

		public void UpdateMassAndInertia(PhysicsBodyId bodyId, float invMass)
		{
		}

		public void CalculateWorldInvInertiaTensorMatrix(PhysicsBodyId bodyId, Span<float> worldInvInertiaTensorMatrix)
		{
		}

		public void SetLinearVelocity(PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 linearVelocity)
		{
		}

		public void SetAngularVelocity(PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 angularVelocity)
		{
		}

		public void SetLocalAngularVelocity(PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 localAngularVelocity)
		{
		}

		public Vector3 GetLinearVelocityAtPointByWorldOffset(PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 worldOffset)
		{
			return default(Vector3);
		}

		public void ApplyCentralWorldForce(PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 value, PhysicsForceType forceType, PhysicsForceDurationType forceDurationType)
		{
		}

		public void ApplyCentralLocalForce(PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 value, PhysicsForceType forceType, PhysicsForceDurationType forceDurationType)
		{
		}

		public void ApplyWorldTorque(PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 value, PhysicsForceType forceType, PhysicsForceDurationType forceDurationType)
		{
		}

		public void ApplyLocalTorque(PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 value, PhysicsForceType forceType, PhysicsForceDurationType forceDurationType)
		{
		}

		public void ApplyWorldForce(PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 force, [In][IsReadOnly] ref Vector3 worldOffset, PhysicsForceType forceType, PhysicsForceDurationType forceDurationType)
		{
		}

		public void ApplyLocalForce(PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 force, [In][IsReadOnly] ref Vector3 localOffset, PhysicsForceType forceType, PhysicsForceDurationType forceDurationType)
		{
		}

		private Vector3 GetForceValue([In][IsReadOnly] ref Vector3 value, PhysicsForceDurationType forceDurationType)
		{
			return default(Vector3);
		}

		public int CalculateRuntimeShapesContact(PhysicsBodyId bodyId1, [In][IsReadOnly] ref Vector3 shapePosition1, [In][IsReadOnly] ref Quaternion shapeOrientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, [In][IsReadOnly] ref Vector3 shapePosition2, [In][IsReadOnly] ref Quaternion shapeOrientation2, ShapeType shapeType2, int shapeId2, [In][IsReadOnly] ref ManifoldSettings manifoldSettings, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}

		public bool IsSphereIntersectRuntimeBody([In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId)
		{
			return false;
		}

		public bool IsSphereIntersectBakedBody([In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId)
		{
			return false;
		}

		public int CalculateRuntimeVsBakedShapesContact(PhysicsBodyId bodyId1, [In][IsReadOnly] ref Vector3 shapePosition1, [In][IsReadOnly] ref Quaternion shapeOrientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, StaticShapeType shapeType2, int shapeId2, [In][IsReadOnly] ref ManifoldSettings manifoldSettings, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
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

		public void Overlaps([In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void Overlaps(float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsBakedStatic([In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsBakedStatic(float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsRuntimeStatic([In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsRuntimeStatic(float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsRuntimeDynamic([In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsRuntimeDynamic(float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsRuntime([In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsRuntime(float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsStatic([In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void OverlapsStatic(float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result)
		{
		}

		public void Raycast(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void RaycastBakedStatic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void RaycastRuntimeStatic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void RaycastRuntimeDynamic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void RaycastStatic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void RaycastDynamic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void RaycastBody(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, PhysicsBodyId bodyId, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void Raycast([In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void RaycastBakedStatic([In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void RaycastRuntimeStatic([In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void RaycastRuntimeDynamic([In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void RaycastStatic([In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void RaycastDynamic([In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public void RaycastBody([In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, PhysicsBodyId bodyId, bool calculateSurfaceType, RaycastResult result)
		{
		}

		public int GetBodyType(PhysicsBodyId bodyId)
		{
			return 0;
		}

		public Vector3 GetBodyPosition(PhysicsBodyId bodyId)
		{
			return default(Vector3);
		}

		public Quaternion GetBodyOrientation(PhysicsBodyId bodyId)
		{
			return default(Quaternion);
		}

		public Vector3 GetBodyLinearVelocity(PhysicsBodyId bodyId)
		{
			return default(Vector3);
		}

		public Vector3 GetBodyAngularVelocity(PhysicsBodyId bodyId)
		{
			return default(Vector3);
		}

		public Vector3 GetBodyLocalLinearVelocity(PhysicsBodyId bodyId)
		{
			return default(Vector3);
		}

		public Vector3 GetBodyLocalAngularVelocity(PhysicsBodyId bodyId)
		{
			return default(Vector3);
		}

		public void GetBodyTransformMatrix(PhysicsBodyId bodyId, [In][IsReadOnly] ref Span<float> transformMatrix)
		{
		}

		public ShapeType GetShapeType(PhysicsBodyId bodyId)
		{
			return ShapeType.Player;
		}

		public int GetShapeId(PhysicsBodyId bodyId)
		{
			return 0;
		}

		public StaticShapeType GetStaticShapeType(PhysicsBodyId bodyId)
		{
			return StaticShapeType.Box;
		}

		public int GetStaticShapeId(PhysicsBodyId bodyId)
		{
			return 0;
		}

		public bool ContainsBody(PhysicsBodyId bodyId)
		{
			return false;
		}

		public AABB GetBodyAABB(PhysicsBodyId bodyId)
		{
			return default(AABB);
		}

		public OBB GetBodyOBB(PhysicsBodyId bodyId)
		{
			return default(OBB);
		}

		public int FindContactIdForBodies(PhysicsBodyId bodyId1, PhysicsBodyId bodyId2)
		{
			return 0;
		}

		public bool IsBodiesTouching(PhysicsBodyId bodyId1, PhysicsBodyId bodyId2)
		{
			return false;
		}

		public bool IsBodyTouchBodiesSet(PhysicsBodyId bodyId, HashSet<PhysicsBodyId> bodiesSet)
		{
			return false;
		}

		public void GetTouchingBodies(PhysicsBodyId bodyId, List<PhysicsBodyId> result)
		{
		}

		public bool IsBodyTouchAny(PhysicsBodyId bodyId)
		{
			return false;
		}

		public bool IsBodyTouchAnyWithSameDirectionNormal(PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 direction, float dotEps)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private PhysicsShapesData GetRuntimeShapesByLayerType(PhysicsRuntimeLayerType layerType)
		{
			return null;
		}
	}
}

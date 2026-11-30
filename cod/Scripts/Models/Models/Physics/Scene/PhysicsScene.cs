using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.BVHTree;
using Models.Physics.BroadPhase.BroadPhaseCallbacks;
using Models.Physics.BroadPhase.BroadPhaseContacts;
using Models.Physics.BroadPhase.Data;
using Models.Physics.BroadPhase.Utils;
using Models.Physics.Collections.Data;
using Models.Physics.Constraints.Data;
using Models.Physics.Manifolds.Data;
using Models.Physics.Manifolds.Data.Input;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.NarrowPhase.NarrowPhaseCallbacks;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.PhysicsBodies;
using Models.Physics.PhysicsInertiaTensorCalculator;
using Models.Physics.RegularGrid;
using Models.Physics.RigidBodies.Data;
using Models.Physics.Solvers;
using Models.Physics.StaticBodies.Data;
using Models.Physics.Types;
using Models.Physics.Utils;
using Models.References.Physics;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Models.Physics.Scene
{
	public class PhysicsScene : IPhysicsScene
	{
		[BurstCompile]
		private struct SequentialImpulsesIterativeSolveJob : IJobParallelFor
		{
			public SequentialImpulsesIterativeSolverData SolverData;

			[ReadOnly]
			public int SolverIterationsCount;

			[ReadOnly]
			public float Dt;

			public void Execute(int index)
			{
			}
		}

		private readonly PhysicsSceneSettingsDescription _settings;

		private readonly IBVHTree _bvhTree;

		private readonly IPhysicsRegularGrid _regularGrid;

		private readonly IBroadPhaseContacts _broadPhaseContacts;

		private readonly IPhysicsInertiaTensorCalculator _inertiaTensorCalculator;

		private readonly BroadPhaseContactInfo _broadPhaseContactInfo;

		private static readonly PhysicsManifoldInputData _manifoldInput;

		private static readonly PhysicsManifoldOutputData _manifoldOutput;

		private readonly ManifoldSettings _manifoldSettings;

		private static readonly PhysicsListData<NarrowPhaseContactCache> _contactCachesPrevMock;

		private static readonly PhysicsListData<NarrowPhaseContactCache> _contactCachesMock;

		private static SequentialImpulsesIterativeSolveJob _solverJob;

		private static bool _solverDataInitialized;

		private readonly float _dt;

		private readonly float _allowedPenetration;

		private readonly List<int> _queryResult;

		private readonly List<int> _broadPhaseContactsForRemove;

		private PhysicsBodyId[] _islandBodiesQueue;

		public PhysicsScene(PhysicsSceneContext context)
		{
		}

		public void InitializeBakedStaticTreeUnsafe(PhysicsData data, int nodesCount)
		{
		}

		public void CreateBakedStaticTreeLeafNodeUnsafe(PhysicsData data, int userType, StaticShapeType shapeType, int shapeId, int treeId, int parent)
		{
		}

		public void CreateBakedStaticTreeInternalNodeUnsafe(PhysicsData data, int treeId, int parent, int child1, int child2)
		{
		}

		public PhysicsBodyId CreateBakedStaticUnsafe(PhysicsData data, int userType, StaticShapeType shapeType, int shapeId)
		{
			return default(PhysicsBodyId);
		}

		public void FreeBakedStaticUnsafe(PhysicsData data, PhysicsBodyId bodyId)
		{
		}

		public PhysicsBodyId CreateStatic(PhysicsData data, int userType, [In][IsReadOnly] ref Vector3 position, ShapeType shapeType, int shapeId)
		{
			return default(PhysicsBodyId);
		}

		public PhysicsBodyId CreateStatic(PhysicsData data, int userType, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, ShapeType shapeType, int shapeId)
		{
			return default(PhysicsBodyId);
		}

		public PhysicsBodyId CreateKinematic(PhysicsData data, int userType, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, ShapeType shapeType, int shapeId)
		{
			return default(PhysicsBodyId);
		}

		public PhysicsBodyId CreateDynamic(PhysicsData data, int userType, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, ShapeType shapeType, int shapeId, float invMass)
		{
			return default(PhysicsBodyId);
		}

		public PhysicsBodyId CreateDynamic(PhysicsData data, int userType, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, ShapeType shapeType, int shapeId, float invMass, [In][IsReadOnly] ref Vector3 localInvICol0, [In][IsReadOnly] ref Vector3 localInvICol1, [In][IsReadOnly] ref Vector3 localInvICol2)
		{
			return default(PhysicsBodyId);
		}

		private PhysicsBodyId CreateDynamic(PhysicsData data, int userType, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, ShapeType shapeType, int shapeId)
		{
			return default(PhysicsBodyId);
		}

		public PhysicsBodyId CreatePlayer(PhysicsData data, [In][IsReadOnly] ref Vector3 position, int shapeId, float invMass)
		{
			return default(PhysicsBodyId);
		}

		public void Free(PhysicsData data, PhysicsBodyId bodyId)
		{
		}

		public void TickPrepare(PhysicsData data)
		{
		}

		public void TickContactsUpdate(PhysicsData data, IBroadPhaseCallback broadPhaseCallback, INarrowPhaseCallback narrowPhaseCallback)
		{
		}

		public void TickContactsSolve(PhysicsData data)
		{
		}

		public bool IsHaveChangedBodiesForNextTick(PhysicsData data)
		{
			return false;
		}

		public void SetChangedBodiesForNextTick(PhysicsData data, ReadOnlySpan<PhysicsBodyId> changedBodies)
		{
		}

		private void PrepareStep(PhysicsData data)
		{
		}

		private void BroadPhaseStep(PhysicsData data, IBroadPhaseCallback broadPhaseCallback)
		{
		}

		private void BroadPhaseRemoveOldContacts(PhysicsData data, IBroadPhaseCallback broadPhaseCallback)
		{
		}

		private void BroadPhaseFindNewContacts(PhysicsData data, IBroadPhaseCallback broadPhaseCallback)
		{
		}

		private void NarrowPhaseStep(PhysicsData data, INarrowPhaseCallback narrowPhaseCallback)
		{
		}

		private void NarrowPhaseGetContactFromPrevData(ref BroadPhaseContactData broadPhaseContact, int newContactPointsStartPointer, PhysicsListData<ManifoldPoint> narrowPhaseContactPointsManifoldsPrev, PhysicsListData<NarrowPhaseContactPointInfo> narrowPhaseContactPointsInfoPrev, PhysicsListData<ManifoldPoint> narrowPhaseContactPointsManifolds, PhysicsListData<NarrowPhaseContactPointInfo> narrowPhaseContactPointsInfo, int newContactCachesStartPointer, PhysicsListData<NarrowPhaseContactCache> narrowPhaseContactCachesPrev, PhysicsListData<NarrowPhaseContactCache> narrowPhaseContactCaches)
		{
		}

		private void ClearChangedBodies(PhysicsData data)
		{
		}

		private void SolveStep(PhysicsData data)
		{
		}

		private void SleepStep(PhysicsData data)
		{
		}

		private void CollectIslandsStep(PhysicsData data)
		{
		}

		private void SolveIslandsStep(PhysicsData data)
		{
		}

		private static void AddRuntimeBodiesContactToSolver(ref SequentialImpulsesIterativeSolverData solverData, ref RigidBodyData contactBody1, ref RigidBodyData contactBody2, ref ManifoldPoint manifoldPoint, float restitution, float friction, float errorCorrection)
		{
		}

		private static void AddRuntimeVsBakedBodiesContactToSolver(ref SequentialImpulsesIterativeSolverData solverData, ref RigidBodyData contactBody1, ref ManifoldPoint manifoldPoint, float restitution, float friction, float errorCorrection)
		{
		}

		private void AddConstraints(PhysicsData data, ref SequentialImpulsesIterativeSolverData solverData, [In][IsReadOnly] ref Span<PhysicsBodyId> bodies, PhysicsLinkedListData<ConstraintPointersData> constraintPointersData, PhysicsConstraintsData constraintsData)
		{
		}

		private void AddBodiesContactEvent(PhysicsData data, ref BroadPhaseContactData contact)
		{
		}

		private void IntegratePositionsStep(PhysicsData data)
		{
		}

		public void ClearContactEvents(PhysicsData data)
		{
		}

		public void Warp(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
		}

		public bool IsEnabled(PhysicsData data, PhysicsBodyId bodyId)
		{
			return false;
		}

		public void SetEnabled(PhysicsData data, PhysicsBodyId bodyId, bool value)
		{
		}

		private void RecalculateAABBInSpatialStructForBody(PhysicsData data, PhysicsBodyId bodyId, ref RigidBodyData body)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool IsSleeping(PhysicsData data, PhysicsBodyId bodyId)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int GetSleepCounter(PhysicsData data, PhysicsBodyId bodyId)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetSleepCounter(PhysicsData data, PhysicsBodyId bodyId, int value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool IsSleepingBody(ref RigidBodyData body)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Awake(PhysicsData data, PhysicsBodyId bodyId)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void AwakeBody(PhysicsData data, PhysicsBodyId bodyId, ref RigidBodyData body)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void AwakeBodyUnsafe(PhysicsData data, PhysicsBodyId bodyId, ref RigidBodyData body)
		{
		}

		public void AwakeRuntimeBodyAllNotStaticContacts(PhysicsData data, PhysicsBodyId bodyId)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void TrySleepBodyUnsafe(PhysicsData data, ref RigidBodyData body)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void ForceSleep(PhysicsData data, PhysicsBodyId bodyId)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void ForceSleepBody(PhysicsData data, ref RigidBodyData body)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void SleepBodyUnsafe(PhysicsData data, ref RigidBodyData body)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void MarkChanged(PhysicsData data, PhysicsBodyId bodyId)
		{
		}

		public void UpdateMassAndInertia(PhysicsData data, PhysicsBodyId bodyId, float invMass)
		{
		}

		private void SetMassAndInertia(PhysicsData data, PhysicsBodyId bodyId, float invMass, [In][IsReadOnly] ref Vector3 localInvICol0, [In][IsReadOnly] ref Vector3 localInvICol1, [In][IsReadOnly] ref Vector3 localInvICol2)
		{
		}

		public void SetLinearVelocity(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 linearVelocity)
		{
		}

		public void SetAngularVelocity(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 angularVelocity)
		{
		}

		public Vector3 GetLinearVelocityAtPointByWorldOffset(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 worldOffset)
		{
			return default(Vector3);
		}

		public void ApplyCentralWorldForce(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 force)
		{
		}

		public void ApplyCentralWorldForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 acceleration)
		{
		}

		public void ApplyCentralLocalForce(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 force)
		{
		}

		public void ApplyCentralLocalForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 acceleration)
		{
		}

		public void ApplyWorldTorque(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 torque)
		{
		}

		public void ApplyWorldTorqueWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 acceleration)
		{
		}

		public void ApplyLocalTorque(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 torque)
		{
		}

		public void ApplyLocalTorqueWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 acceleration)
		{
		}

		public void ApplyWorldForce(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 force, [In][IsReadOnly] ref Vector3 worldOffset)
		{
		}

		public void ApplyWorldForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 acceleration, [In][IsReadOnly] ref Vector3 worldOffset)
		{
		}

		public void ApplyLocalForce(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 force, [In][IsReadOnly] ref Vector3 localOffset)
		{
		}

		public void ApplyLocalForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 acceleration, [In][IsReadOnly] ref Vector3 localOffset)
		{
		}

		private void ApplyCentralWorldForce(ref RigidBodyData body, [In][IsReadOnly] ref Vector3 force)
		{
		}

		private void ApplyWorldTorque(ref RigidBodyData body, [In][IsReadOnly] ref Vector3 torque)
		{
		}

		private void ApplyCentralWorldForceWithAccelerationMode(ref RigidBodyData body, [In][IsReadOnly] ref Vector3 acceleration)
		{
		}

		private void ApplyWorldTorqueWithAccelerationMode(ref RigidBodyData body, [In][IsReadOnly] ref Vector3 acceleration)
		{
		}

		public int CalculateRuntimeShapesContact(PhysicsData data, PhysicsBodyId bodyId1, [In][IsReadOnly] ref Vector3 shapePosition1, [In][IsReadOnly] ref Quaternion shapeOrientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, [In][IsReadOnly] ref Vector3 shapePosition2, [In][IsReadOnly] ref Quaternion shapeOrientation2, ShapeType shapeType2, int shapeId2, [In][IsReadOnly] ref ManifoldSettings manifoldSettings, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}

		public bool IsSphereIntersectRuntimeBody(PhysicsData data, [In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId)
		{
			return false;
		}

		public bool IsSphereIntersectBakedBody(PhysicsData data, [In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId)
		{
			return false;
		}

		public int CalculateRuntimeVsBakedShapesContact(PhysicsData data, PhysicsBodyId bodyId1, [In][IsReadOnly] ref Vector3 shapePosition1, [In][IsReadOnly] ref Quaternion shapeOrientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, StaticShapeType shapeType2, int shapeId2, [In][IsReadOnly] ref ManifoldSettings manifoldSettings, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}

		private void AddBroadPhaseRuntimeBodiesContact(PhysicsData data, PhysicsBodyId bodyId1, PhysicsBodyId bodyId2, int contactFlags)
		{
		}

		private void AddBroadPhaseRuntimeVsBakedBodiesContact(PhysicsData data, PhysicsBodyId bodyId1, PhysicsBodyId bodyId2, int contactFlags)
		{
		}

		private void RemoveBroadPhaseContact(PhysicsData data, int contactId)
		{
		}

		private void AddToChangedGroup(PhysicsData data, PhysicsBodyId bodyId)
		{
		}

		private void RemoveFromChangedGroup(PhysicsData data, PhysicsBodyId bodyId)
		{
		}

		private void RemoveFromChangedGroupUnsafe(PhysicsData data, ref RigidBodyData body)
		{
		}

		private void AddToAwakeGroup(PhysicsData data, PhysicsBodyId bodyId)
		{
		}

		private void RemoveFromAwakeGroup(PhysicsData data, PhysicsBodyId bodyId)
		{
		}

		private void RemoveFromAwakeGroupUnsafe(PhysicsData data, ref RigidBodyData body)
		{
		}

		private void AddToTerrainGroup(PhysicsData data, PhysicsBodyId bodyId)
		{
		}

		private void RemoveFromTerrainGroup(PhysicsData data, PhysicsBodyId bodyId)
		{
		}

		private void AddToIslandSourcesGroup(PhysicsData data, PhysicsBodyId bodyId)
		{
		}

		private void RemoveFromIslandSourcesGroup(PhysicsData data, PhysicsBodyId bodyId)
		{
		}

		private void AddToConstraintPointersGroup(PhysicsData data, PhysicsBodyId bodyId)
		{
		}

		private void RemoveFromConstraintPointersGroup(PhysicsData data, PhysicsBodyId bodyId)
		{
		}

		private void TryAwakeContact(PhysicsData data, int contactId, bool isContactRemoved)
		{
		}

		private float GetErrorCorrectionForRuntimeBodies(ref RigidBodyData contactBody1, ref RigidBodyData contactBody2)
		{
			return 0f;
		}

		private float GetErrorCorrectionForRuntimeVsBakedBodies(ref RigidBodyData contactBody1, ref StaticBodyData contactBody2)
		{
			return 0f;
		}

		public void CalculateWorldInvInertiaTensorMatrix(PhysicsData data, PhysicsBodyId bodyId, Span<float> worldInvInertiaTensorMatrix)
		{
		}

		private void TryRecalculateWorldInvInertiaTensorForBody(ref RigidBodyData body)
		{
		}

		private bool IsRuntimeBodiesOverlapsAABB(PhysicsData data, PhysicsBodyId bodyId1, ref RigidBodyData body1, PhysicsBodyId bodyId2, ref RigidBodyData body2)
		{
			return false;
		}

		private bool IsRuntimeBodyVsBakedBodyOverlapsAABB(PhysicsData data, PhysicsBodyId bodyId1, ref RigidBodyData body1, PhysicsBodyId bodyId2, ref StaticBodyData body2)
		{
			return false;
		}

		PhysicsBodyId IPhysicsScene.CreateStatic(PhysicsData data, int userType, [In][IsReadOnly] ref Vector3 position, ShapeType shapeType, int shapeId)
		{
			return default(PhysicsBodyId);
		}

		PhysicsBodyId IPhysicsScene.CreateStatic(PhysicsData data, int userType, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, ShapeType shapeType, int shapeId)
		{
			return default(PhysicsBodyId);
		}

		PhysicsBodyId IPhysicsScene.CreateKinematic(PhysicsData data, int userType, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, ShapeType shapeType, int shapeId)
		{
			return default(PhysicsBodyId);
		}

		PhysicsBodyId IPhysicsScene.CreateDynamic(PhysicsData data, int userType, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, ShapeType shapeType, int shapeId, float invMass)
		{
			return default(PhysicsBodyId);
		}

		PhysicsBodyId IPhysicsScene.CreateDynamic(PhysicsData data, int userType, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, ShapeType shapeType, int shapeId, float invMass, [In][IsReadOnly] ref Vector3 localInvICol0, [In][IsReadOnly] ref Vector3 localInvICol1, [In][IsReadOnly] ref Vector3 localInvICol2)
		{
			return default(PhysicsBodyId);
		}

		PhysicsBodyId IPhysicsScene.CreatePlayer(PhysicsData data, [In][IsReadOnly] ref Vector3 position, int shapeId, float invMass)
		{
			return default(PhysicsBodyId);
		}

		void IPhysicsScene.Warp(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
		}

		void IPhysicsScene.SetLinearVelocity(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 linearVelocity)
		{
		}

		void IPhysicsScene.SetAngularVelocity(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 angularVelocity)
		{
		}

		Vector3 IPhysicsScene.GetLinearVelocityAtPointByWorldOffset(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 worldOffset)
		{
			return default(Vector3);
		}

		void IPhysicsScene.ApplyCentralWorldForce(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 force)
		{
		}

		void IPhysicsScene.ApplyCentralWorldForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 acceleration)
		{
		}

		void IPhysicsScene.ApplyCentralLocalForce(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 force)
		{
		}

		void IPhysicsScene.ApplyCentralLocalForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 acceleration)
		{
		}

		void IPhysicsScene.ApplyWorldTorque(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 torque)
		{
		}

		void IPhysicsScene.ApplyWorldTorqueWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 acceleration)
		{
		}

		void IPhysicsScene.ApplyLocalTorque(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 torque)
		{
		}

		void IPhysicsScene.ApplyLocalTorqueWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 acceleration)
		{
		}

		void IPhysicsScene.ApplyWorldForce(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 force, [In][IsReadOnly] ref Vector3 worldOffset)
		{
		}

		void IPhysicsScene.ApplyWorldForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 acceleration, [In][IsReadOnly] ref Vector3 worldOffset)
		{
		}

		void IPhysicsScene.ApplyLocalForce(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 force, [In][IsReadOnly] ref Vector3 localOffset)
		{
		}

		void IPhysicsScene.ApplyLocalForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 acceleration, [In][IsReadOnly] ref Vector3 localOffset)
		{
		}

		int IPhysicsScene.CalculateRuntimeShapesContact(PhysicsData data, PhysicsBodyId bodyId1, [In][IsReadOnly] ref Vector3 shapePosition1, [In][IsReadOnly] ref Quaternion shapeOrientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, [In][IsReadOnly] ref Vector3 shapePosition2, [In][IsReadOnly] ref Quaternion shapeOrientation2, ShapeType shapeType2, int shapeId2, [In][IsReadOnly] ref ManifoldSettings manifoldSettings, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}

		int IPhysicsScene.CalculateRuntimeVsBakedShapesContact(PhysicsData data, PhysicsBodyId bodyId1, [In][IsReadOnly] ref Vector3 shapePosition1, [In][IsReadOnly] ref Quaternion shapeOrientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, StaticShapeType shapeType2, int shapeId2, [In][IsReadOnly] ref ManifoldSettings manifoldSettings, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}

		bool IPhysicsScene.IsSphereIntersectRuntimeBody(PhysicsData data, [In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId)
		{
			return false;
		}

		bool IPhysicsScene.IsSphereIntersectBakedBody(PhysicsData data, [In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId)
		{
			return false;
		}
	}
}

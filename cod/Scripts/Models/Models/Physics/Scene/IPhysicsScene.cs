using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.BroadPhase.BroadPhaseCallbacks;
using Models.Physics.Manifolds.Data;
using Models.Physics.NarrowPhase.NarrowPhaseCallbacks;
using Models.Physics.PhysicsBodies;
using Models.Physics.Types;
using Models.Physics.Utils;

namespace Models.Physics.Scene
{
	public interface IPhysicsScene
	{
		void InitializeBakedStaticTreeUnsafe(PhysicsData data, int nodesCount);

		void CreateBakedStaticTreeLeafNodeUnsafe(PhysicsData data, int userType, StaticShapeType shapeType, int shapeId, int treeId, int parent);

		void CreateBakedStaticTreeInternalNodeUnsafe(PhysicsData data, int treeId, int parent, int child1, int child2);

		PhysicsBodyId CreateBakedStaticUnsafe(PhysicsData data, int userType, StaticShapeType shapeType, int shapeId);

		void FreeBakedStaticUnsafe(PhysicsData data, PhysicsBodyId bodyId);

		PhysicsBodyId CreateStatic(PhysicsData data, int userType, [In][IsReadOnly] ref Vector3 position, ShapeType shapeType, int shapeId);

		PhysicsBodyId CreateStatic(PhysicsData data, int userType, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, ShapeType shapeType, int shapeId);

		PhysicsBodyId CreateKinematic(PhysicsData data, int userType, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, ShapeType shapeType, int shapeId);

		PhysicsBodyId CreateDynamic(PhysicsData data, int userType, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, ShapeType shapeType, int shapeId, float invMass);

		PhysicsBodyId CreateDynamic(PhysicsData data, int userType, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, ShapeType shapeType, int shapeId, float invMass, [In][IsReadOnly] ref Vector3 localInvICol0, [In][IsReadOnly] ref Vector3 localInvICol1, [In][IsReadOnly] ref Vector3 localInvICol2);

		PhysicsBodyId CreatePlayer(PhysicsData data, [In][IsReadOnly] ref Vector3 position, int shapeId, float invMass);

		void Free(PhysicsData data, PhysicsBodyId bodyId);

		void TickPrepare(PhysicsData data);

		void TickContactsUpdate(PhysicsData data, IBroadPhaseCallback broadPhaseCallback, INarrowPhaseCallback narrowPhaseCallback);

		void TickContactsSolve(PhysicsData data);

		void ClearContactEvents(PhysicsData data);

		bool IsHaveChangedBodiesForNextTick(PhysicsData data);

		void SetChangedBodiesForNextTick(PhysicsData data, ReadOnlySpan<PhysicsBodyId> changedBodies);

		void Warp(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation);

		bool IsEnabled(PhysicsData data, PhysicsBodyId bodyId);

		void SetEnabled(PhysicsData data, PhysicsBodyId bodyId, bool value);

		bool IsSleeping(PhysicsData data, PhysicsBodyId bodyId);

		int GetSleepCounter(PhysicsData data, PhysicsBodyId bodyId);

		void SetSleepCounter(PhysicsData data, PhysicsBodyId bodyId, int value);

		void Awake(PhysicsData data, PhysicsBodyId bodyId);

		void AwakeRuntimeBodyAllNotStaticContacts(PhysicsData data, PhysicsBodyId bodyId);

		void ForceSleep(PhysicsData data, PhysicsBodyId bodyId);

		void MarkChanged(PhysicsData data, PhysicsBodyId bodyId);

		void UpdateMassAndInertia(PhysicsData data, PhysicsBodyId bodyId, float invMass);

		void CalculateWorldInvInertiaTensorMatrix(PhysicsData data, PhysicsBodyId bodyId, Span<float> worldInvInertiaTensorMatrix);

		void SetLinearVelocity(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 linearVelocity);

		void SetAngularVelocity(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 angularVelocity);

		Vector3 GetLinearVelocityAtPointByWorldOffset(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 worldOffset);

		void ApplyCentralWorldForce(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 force);

		void ApplyCentralWorldForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 acceleration);

		void ApplyCentralLocalForce(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 force);

		void ApplyCentralLocalForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 acceleration);

		void ApplyWorldTorque(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 torque);

		void ApplyWorldTorqueWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 acceleration);

		void ApplyLocalTorque(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 torque);

		void ApplyLocalTorqueWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 acceleration);

		void ApplyWorldForce(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 force, [In][IsReadOnly] ref Vector3 worldOffset);

		void ApplyWorldForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 acceleration, [In][IsReadOnly] ref Vector3 worldOffset);

		void ApplyLocalForce(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 force, [In][IsReadOnly] ref Vector3 localOffset);

		void ApplyLocalForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 acceleration, [In][IsReadOnly] ref Vector3 localOffset);

		int CalculateRuntimeShapesContact(PhysicsData data, PhysicsBodyId bodyId1, [In][IsReadOnly] ref Vector3 shapePosition1, [In][IsReadOnly] ref Quaternion shapeOrientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, [In][IsReadOnly] ref Vector3 shapePosition2, [In][IsReadOnly] ref Quaternion shapeOrientation2, ShapeType shapeType2, int shapeId2, [In][IsReadOnly] ref ManifoldSettings manifoldSettings, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds);

		int CalculateRuntimeVsBakedShapesContact(PhysicsData data, PhysicsBodyId bodyId1, [In][IsReadOnly] ref Vector3 shapePosition1, [In][IsReadOnly] ref Quaternion shapeOrientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, StaticShapeType shapeType2, int shapeId2, [In][IsReadOnly] ref ManifoldSettings manifoldSettings, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds);

		bool IsSphereIntersectRuntimeBody(PhysicsData data, [In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId);

		bool IsSphereIntersectBakedBody(PhysicsData data, [In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId);
	}
}

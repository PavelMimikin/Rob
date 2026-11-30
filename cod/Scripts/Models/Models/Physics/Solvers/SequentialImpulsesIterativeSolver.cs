using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.PhysicsBodies;
using Unity.Collections;
using Unity.Mathematics;

namespace Models.Physics.Solvers
{
	public static class SequentialImpulsesIterativeSolver
	{
		public static SequentialImpulsesIterativeSolverData BuildData(float minRestitutionVelocity, float stopConditionCorrectiveImpulse, int islandsCapacity = 8, int bodiesCapacity = 256, int contactsCapacity = 256, int staticContactsCapacity = 256, int frictionStaticContactsCapacity = 256, int dynamicContactsCapacity = 256, int jointsCapacity = 256)
		{
			return default(SequentialImpulsesIterativeSolverData);
		}

		public static void UpdateIslandsCapacity(ref SequentialImpulsesIterativeSolverData data, int islandsCount)
		{
		}

		public static void UpdateBodiesCapacity(ref SequentialImpulsesIterativeSolverData data, int bodiesCount)
		{
		}

		public static void AlignContactsAndJointsCapacityWithRawData(ref SequentialImpulsesIterativeSolverData data)
		{
		}

		public static int AddBody(ref SequentialImpulsesIterativeSolverData data, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, [In][IsReadOnly] ref Vector3 linearVelocity, [In][IsReadOnly] ref Vector3 angularVelocity, float invMass, [In][IsReadOnly] ref Vector3 localInvICol0, [In][IsReadOnly] ref Vector3 localInvICol1, [In][IsReadOnly] ref Vector3 localInvICol2)
		{
			return 0;
		}

		public static int AddContact(ref SequentialImpulsesIterativeSolverData data, int bodyIndex1, int bodyIndex2, [In][IsReadOnly] ref Vector3 worldPositionOnA, [In][IsReadOnly] ref Vector3 worldPositionOnB, [In][IsReadOnly] ref Vector3 worldNormalOnB, float distance, float errorCorrection, float restitution)
		{
			return 0;
		}

		public static int AddStaticContact(ref SequentialImpulsesIterativeSolverData data, int bodyIndex1, [In][IsReadOnly] ref Vector3 worldPositionOnA, [In][IsReadOnly] ref Vector3 worldNormalOnB, float distance, float errorCorrection, float restitution)
		{
			return 0;
		}

		public static void AddFrictionToStaticContact(ref SequentialImpulsesIterativeSolverData data, int bodyIndex1, [In][IsReadOnly] ref Vector3 worldPositionOnA, [In][IsReadOnly] ref Vector3 worldNormalOnB, int staticContactRawIndex, float friction)
		{
		}

		public static int AddDynamicContact(ref SequentialImpulsesIterativeSolverData data, int bodyIndex1, int bodyIndex2, [In][IsReadOnly] ref Vector3 worldPositionOnA, [In][IsReadOnly] ref Vector3 worldPositionOnB, [In][IsReadOnly] ref Vector3 worldNormalOnB, float distance, float errorCorrection, float restitution)
		{
			return 0;
		}

		public static int AddDistanceJoint(ref SequentialImpulsesIterativeSolverData data, int bodyIndex, [In][IsReadOnly] ref Vector3 positionOffset, [In][IsReadOnly] ref Vector3 planePoint, [In][IsReadOnly] ref Vector3 planeNormal, float distance, float errorCorrection)
		{
			return 0;
		}

		public static int AddLinearVelocityLimitationJoint(ref SequentialImpulsesIterativeSolverData data, int bodyIndex, [In][IsReadOnly] ref Vector3 normal)
		{
			return 0;
		}

		public static void Solve(ref SequentialImpulsesIterativeSolverData data, int islandIndex, int iterationsCount, float dt)
		{
		}

		private static void ClearCorrectionVelocities(ref SequentialImpulsesIterativeSolverData data, [In][IsReadOnly] ref SequentialImpulsesIterativeSolverIslandData island)
		{
		}

		private static void CalculateBodiesInvMassMatrices(ref SequentialImpulsesIterativeSolverData data, [In][IsReadOnly] ref SequentialImpulsesIterativeSolverIslandData island)
		{
		}

		private static void InitializeContacts(ref SequentialImpulsesIterativeSolverData data, [In][IsReadOnly] ref SequentialImpulsesIterativeSolverIslandData island)
		{
		}

		private static void InitializeStaticContacts(ref SequentialImpulsesIterativeSolverData data, [In][IsReadOnly] ref SequentialImpulsesIterativeSolverIslandData island)
		{
		}

		private static void InitializeFrictionStaticContacts(ref SequentialImpulsesIterativeSolverData data, [In][IsReadOnly] ref SequentialImpulsesIterativeSolverIslandData island)
		{
		}

		private static void InitializeDynamicContacts(ref SequentialImpulsesIterativeSolverData data, [In][IsReadOnly] ref SequentialImpulsesIterativeSolverIslandData island)
		{
		}

		private static void InitializeDistanceNormalConstraints(ref SequentialImpulsesIterativeSolverData data, [In][IsReadOnly] ref SequentialImpulsesIterativeSolverIslandData island)
		{
		}

		private static void InitializeLinearVelocityLimitationConstraints(ref SequentialImpulsesIterativeSolverData data, [In][IsReadOnly] ref SequentialImpulsesIterativeSolverIslandData island)
		{
		}

		private static void SolveIterations(ref SequentialImpulsesIterativeSolverData data, [In][IsReadOnly] ref SequentialImpulsesIterativeSolverIslandData island, int iterationsCount, float dt)
		{
		}

		public static void GetResult(ref SequentialImpulsesIterativeSolverData data, int islandIndex, out ReadOnlySpan<PhysicsBodyId> bodiesExternalIds, out ReadOnlySpan<float3> bodiesVelocityCorrectionVelocities, out ReadOnlySpan<float3> bodiesPositionCorrectionVelocities)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			bodiesExternalIds = default(ReadOnlySpan<PhysicsBodyId>);
			bodiesVelocityCorrectionVelocities = default(ReadOnlySpan<float3>);
			bodiesPositionCorrectionVelocities = default(ReadOnlySpan<float3>);
		}

		public static void Clear(ref SequentialImpulsesIterativeSolverData data)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void CopyNativeArray<T>([In][IsReadOnly] ref NativeArray<T> source, NativeArray<T> destination) where T : struct
		{
		}
	}
}

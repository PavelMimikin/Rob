using Models.Physics.PhysicsBodies;
using Models.Physics.Solvers.Settings;
using Unity.Collections;
using Unity.Mathematics;

namespace Models.Physics.Solvers
{
	public struct SequentialImpulsesIterativeSolverData
	{
		public float AllowedPenetration;

		public float MinRestitutionVelocity;

		public float StopConditionCorrectiveImpulse;

		public int BodiesCount;

		public int ContactsRawCount;

		public int StaticContactsRawCount;

		public int FrictionStaticContactsRawCount;

		public int DynamicContactsRawCount;

		public int DistanceNormalConstraintRawCount;

		public int LinearVelocityLimitationConstraintRawCount;

		public int ContactsCount;

		public int StaticContactsCount;

		public int FrictionStaticContactsCount;

		public int DynamicContactsCount;

		public int JointsCount;

		[ReadOnly]
		public NativeArray<SequentialImpulsesIterativeSolverIslandData> Islands;

		[ReadOnly]
		public NativeArray<PhysicsBodyId> BodiesExternalIds;

		[ReadOnly]
		public NativeArray<float3> BodiesPosition;

		[ReadOnly]
		public NativeArray<quaternion> BodiesOrientation;

		[ReadOnly]
		public NativeArray<float3> BodiesVelocities;

		[ReadOnly]
		public NativeArray<float> BodiesInvMass;

		[ReadOnly]
		public NativeArray<float3> BodiesLocalInvI;

		public NativeArray<float3> BodiesInvMassMatrix;

		public NativeArray<float3> BodiesVelocityCorrectionVelocities;

		public NativeArray<float3> BodiesPositionCorrectionVelocities;

		public NativeArray<int> ContactsMap;

		public NativeArray<float3> ContactsJacobian;

		public NativeArray<float3> ContactsImpulseMultiplier;

		public NativeArray<SequentialImpulsesContactSettings> ContactsSettings;

		public NativeArray<int> StaticContactsMap;

		public NativeArray<float3> StaticContactsJacobian;

		public NativeArray<float3> StaticContactsImpulseMultiplier;

		public NativeArray<SequentialImpulsesContactSettings> StaticContactsSettings;

		public NativeArray<int> FrictionStaticContactsMap;

		public NativeArray<float3> FrictionStaticContactsJacobian;

		public NativeArray<float3> FrictionStaticContactsImpulseMultiplier;

		public NativeArray<SequentialImpulsesFrictionSettings> FrictionStaticContactsSettings;

		public NativeArray<int> DynamicContactsMap;

		public NativeArray<float3> DynamicContactsJacobian;

		public NativeArray<float3> DynamicContactsImpulseMultiplier;

		public NativeArray<SequentialImpulsesContactSettings> DynamicContactsSettings;

		public NativeArray<int> JointsMap;

		public NativeArray<float3> JointsJacobian;

		public NativeArray<float3> JointsImpulseMultiplier;

		public NativeArray<SequentialImpulsesJointSettings> JointsSettings;

		[ReadOnly]
		public NativeArray<SequentialImpulsesIterativeSolverContactRawData> ContactsRawData;

		[ReadOnly]
		public NativeArray<SequentialImpulsesIterativeSolverStaticContactRawData> StaticContactsRawData;

		[ReadOnly]
		public NativeArray<SequentialImpulsesIterativeSolverFrictionStaticContactRawData> FrictionStaticContactsRawData;

		[ReadOnly]
		public NativeArray<SequentialImpulsesIterativeSolverDynamicContactRawData> DynamicContactsRawData;

		[ReadOnly]
		public NativeArray<SequentialImpulsesIterativeSolverDistanceNormalConstraintRawData> DistanceNormalConstraintRawData;

		[ReadOnly]
		public NativeArray<SequentialImpulsesIterativeSolverLinearVelocityLimitationConstraintRawData> LinearVelocityLimitationConstraintRawData;

		public NativeArray<float> ContactsVelocityCorrectionAccumulatedImpulses;

		public NativeArray<float> ContactsPositionCorrectionAccumulatedImpulses;

		public NativeArray<float> StaticContactsVelocityCorrectionAccumulatedImpulses;

		public NativeArray<float> StaticContactsPositionCorrectionAccumulatedImpulses;

		public NativeArray<float> FrictionStaticContactsVelocityCorrectionAccumulatedImpulses;

		public NativeArray<float> DynamicContactsVelocityCorrectionAccumulatedImpulses;

		public NativeArray<float> DynamicContactsPositionCorrectionAccumulatedImpulses;

		public NativeArray<float> JointsVelocityCorrectionAccumulatedImpulses;
	}
}

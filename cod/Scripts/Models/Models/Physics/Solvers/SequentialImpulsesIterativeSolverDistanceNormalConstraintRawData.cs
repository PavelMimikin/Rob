using Unity.Mathematics;

namespace Models.Physics.Solvers
{
	public struct SequentialImpulsesIterativeSolverDistanceNormalConstraintRawData
	{
		public int BodyIndex;

		public float3 PositionOffset;

		public float3 PlanePoint;

		public float3 PlaneNormal;

		public float Distance;

		public float ErrorCorrection;
	}
}

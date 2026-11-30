using Unity.Mathematics;

namespace Models.Physics.Solvers
{
	public struct SequentialImpulsesIterativeSolverStaticContactRawData
	{
		public int BodyIndex1;

		public float3 WorldPositionOnA;

		public float3 WorldNormalOnB;

		public float Distance;

		public float ErrorCorrection;

		public float Restitution;
	}
}

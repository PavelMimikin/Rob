using Unity.Mathematics;

namespace Models.Physics.Solvers
{
	public struct SequentialImpulsesIterativeSolverDynamicContactRawData
	{
		public int BodyIndex1;

		public int BodyIndex2;

		public float3 WorldPositionOnA;

		public float3 WorldPositionOnB;

		public float3 WorldNormalOnB;

		public float Distance;

		public float ErrorCorrection;

		public float Restitution;
	}
}

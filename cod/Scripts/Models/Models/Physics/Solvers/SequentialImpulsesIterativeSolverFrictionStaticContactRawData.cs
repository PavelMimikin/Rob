using Unity.Mathematics;

namespace Models.Physics.Solvers
{
	public struct SequentialImpulsesIterativeSolverFrictionStaticContactRawData
	{
		public int BodyIndex1;

		public float3 WorldPositionOnA;

		public float3 WorldNormalOnB;

		public int StaticContactRawIndex;

		public float Friction;
	}
}

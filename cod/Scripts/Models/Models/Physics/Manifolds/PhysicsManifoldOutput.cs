using Models.Physics.Manifolds.Data.Output;

namespace Models.Physics.Manifolds
{
	public static class PhysicsManifoldOutput
	{
		public static void ClearData(PhysicsManifoldOutputData data)
		{
		}

		public static int ReserveManifoldTestOutput(PhysicsManifoldOutputData data, int maxContactPointsCount)
		{
			return 0;
		}

		public static void LinkContactWithManifoldTestOutput(PhysicsManifoldOutputData data, int contactId, int manifoldTestOutputPointersStartIndex, int manifoldTestOutputPointersCount)
		{
		}
	}
}

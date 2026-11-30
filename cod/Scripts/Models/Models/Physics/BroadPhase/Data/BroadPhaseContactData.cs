using Models.Physics.PhysicsBodies;

namespace Models.Physics.BroadPhase.Data
{
	public struct BroadPhaseContactData
	{
		public PhysicsBodyId BodyId1;

		public PhysicsBodyId BodyId2;

		public int Flags;

		public int ContactPointsPrevCount;

		public int ContactPointsPrevStartPointer;

		public int ContactPointsCount;

		public int ContactPointsStartPointer;

		public int ContactCachesCount;

		public int ContactCachesStartPointer;
	}
}

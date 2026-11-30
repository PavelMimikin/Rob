using Models.Physics.Collections.Data;
using Models.Physics.NarrowPhase.Utils;

namespace Models.Physics.Manifolds.Data.Input
{
	public class PhysicsManifoldTestsInputData<T> where T : struct
	{
		private const int _startCapacity = 8;

		public readonly PhysicsListData<T> Inputs;

		public readonly PhysicsListData<NarrowPhaseContactPointInfo> ContactPointInfos;

		public readonly PhysicsListData<PhysicsManifoldTestsInputBodiesData> Bodies;

		public readonly PhysicsListData<PhysicsManifoldTestsInputInternalData> Internals;
	}
}

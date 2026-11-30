using Models.Physics.Collections.Data;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Utils;

namespace Models.Physics.Manifolds.Data.Output
{
	public class PhysicsManifoldOutputData
	{
		private const int _startCapacity = 8;

		public readonly PhysicsListData<PhysicsContactManifoldTestOutputLinkData> ContactManifoldTestOutputLinks;

		public readonly PhysicsListData<ManifoldTestOutputPointer> ManifoldTestOutputPointers;

		public readonly PhysicsListData<ManifoldPoint> ManifoldPointsMemory;

		public readonly PhysicsListData<NarrowPhaseContactPointInfo> ManifoldInfoMemory;
	}
}

using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Utils;

namespace Models.Physics.NarrowPhase.Data
{
	public class PhysicsNarrowPhaseData
	{
		public NarrowPhaseMultiShapeBodyCache[] MultiShapeBodyCache;

		public ManifoldPoint[] PCMOldManifolds;

		public NarrowPhaseContactPointInfo[] PCMOldInfos;

		public ManifoldPoint[] PCMNewManifolds;

		public NarrowPhaseContactPointInfo[] PCMNewInfos;
	}
}

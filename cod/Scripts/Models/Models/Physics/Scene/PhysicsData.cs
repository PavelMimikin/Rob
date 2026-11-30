using System.Collections.Generic;
using Models.Physics.BVHTree;
using Models.Physics.BroadPhase.Data;
using Models.Physics.Collections.Data;
using Models.Physics.Constraints.Data;
using Models.Physics.Contacts.Data;
using Models.Physics.Islands.Data;
using Models.Physics.NarrowPhase.Data;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.PhysicsBodies;
using Models.Physics.RegularGrid.Data;
using Models.Physics.RigidBodies.Data;
using Models.Physics.Shapes.Data;
using Models.Physics.StaticBodies.Data;
using Models.Physics.StaticShapes.Data;
using Models.Physics.Types;
using Models.Physics.Utils;

namespace Models.Physics.Scene
{
	public class PhysicsData
	{
		public PhysicsBodyIdType BakedStaticBodyIdType;

		public BVHTreeData BakedStaticTree;

		public PhysicsStaticShapesData BakedStaticShapes;

		public PhysicsLinkedListData<StaticBodyData> BakedStaticBodies;

		public PhysicsBodyIdType RuntimeStaticBodyIdType;

		public BVHTreeData RuntimeStaticTree;

		public PhysicsShapesData RuntimeStaticShapes;

		public PhysicsLinkedListData<RigidBodyData> RuntimeStaticBodies;

		public PhysicsBodyIdType RuntimeDynamicBodyIdType;

		public PhysicsRegularGridData RuntimeDynamicRegularGrid;

		public PhysicsShapesData RuntimeDynamicShapes;

		public PhysicsLinkedListData<RigidBodyData> RuntimeDynamicBodies;

		public PhysicsLinkedListData<ConstraintPointersData> ConstraintPointers;

		public PhysicsConstraintsData Constraints;

		public PhysicsLinkedListData<PhysicsBodyId> ChangedBodiesGroup;

		public PhysicsLinkedListData<PhysicsBodyId> IslandSourcesBodiesGroup;

		public PhysicsLinkedListData<PhysicsBodyId> AwakeBodiesGroup;

		public PhysicsLinkedListData<PhysicsBodyId> TerrainBodiesGroup;

		public readonly Dictionary<PhysicsBodyId, HashSet<int>> BodiesContacts;

		public readonly Dictionary<PhysicsBodyId, HashSet<PhysicsBodyId>> BodiesContactsGraph;

		public PhysicsLinkedListData<BroadPhaseContactData> BroadPhaseContacts;

		public PhysicsNarrowPhaseData NarrowPhaseData;

		public PhysicsListData<ManifoldPoint> NarrowPhaseContactPointsManifolds;

		public PhysicsListData<NarrowPhaseContactPointInfo> NarrowPhaseContactPointsInfo;

		public PhysicsListData<ManifoldPoint> NarrowPhaseContactPointsManifoldsPrev;

		public PhysicsListData<NarrowPhaseContactPointInfo> NarrowPhaseContactPointsInfoPrev;

		public PhysicsListData<NarrowPhaseContactCache> NarrowPhaseContactCaches;

		public PhysicsListData<NarrowPhaseContactCache> NarrowPhaseContactCachesPrev;

		public int IslandBodiesCount;

		public PhysicsBodyId[] IslandBodies;

		public int[] IslandContacts;

		public PhysicsListData<PhysicsIslandData> Islands;

		public PhysicsListData<PhysicsBodiesContactEventData> BodiesContactEvents;
	}
}

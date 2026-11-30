using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils;
using Models.Models.PhysicsScene;
using Models.Models.WaterZone;
using Models.Physics.BVHTree;
using Models.Physics.Collections.Data;
using Models.Physics.Manifolds.Data;
using Models.Physics.PhysicsBodies;
using Models.Physics.Types;

namespace Models.Models.WorldWaterZonesModel
{
	public class WorldWaterZonesModel : IWorldWaterZonesModel
	{
		private struct WaterZoneLocalData
		{
			public int TreeId;

			public PhysicsBodyId BodyId;

			public Vector3 ShapePosition;

			public Quaternion ShapeOrientation;

			public ShapeType ShapeType;

			public int ShapeId;

			public WaterZoneModel WaterZone;

			public OBB OBB;
		}

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly BVHTree _tree;

		private readonly BVHTreeData _treeData;

		private readonly PhysicsLinkedListData<WaterZoneLocalData> _waterZones;

		private readonly Dictionary<PhysicsBodyId, int> _bodyIdToLocalId;

		private readonly List<int> _queryResult;

		private readonly ManifoldSettings _manifoldSettings;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public WorldWaterZonesModel(PhysicsSceneModel physicsSceneModel, int capacity = 32)
		{
		}

		public void Add(WaterZoneModel waterZone)
		{
		}

		public void Remove(WaterZoneModel waterZone)
		{
		}

		public void Clear()
		{
		}

		public bool TryGetOBB(PhysicsBodyId bodyId, out OBB obb)
		{
			obb = default(OBB);
			return false;
		}

		public void OverlapsQuery([In][IsReadOnly] ref Vector3 min, [In][IsReadOnly] ref Vector3 max, bool excludeDecorative, List<PhysicsBodyId> result)
		{
		}

		public bool IntersectionTest(PhysicsBodyId bodyId, bool useCachedContactsFromPhysics, bool excludeDecorative, out WaterZoneModel result)
		{
			result = null;
			return false;
		}

		void IWorldWaterZonesModel.OverlapsQuery([In][IsReadOnly] ref Vector3 min, [In][IsReadOnly] ref Vector3 max, bool excludeDecorative, List<PhysicsBodyId> result)
		{
		}
	}
}

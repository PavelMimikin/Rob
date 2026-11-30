using System.Collections.Generic;
using Models.Physics.BVHTree;
using Models.Physics.Collections.Data;
using Models.Physics.RegularGrid.Data;

namespace Utils.TriggerZones
{
	public class TriggerZonesSpatialStructData
	{
		public float PositionChangeSqrTolerance;

		public float OrientationChangeSqrTolerance;

		public BVHTreeData TriggerZonesTree;

		public PhysicsRegularGridData EntitiesRegularGrid;

		public PhysicsLinkedListData<TriggerZonesTriggerZoneData> TriggerZones;

		public PhysicsLinkedListLinksData TriggerZonesDynamicGroupLinks;

		public int[] TriggerZonesDynamicGroupTriggerZonesIds;

		public bool[] TriggerZonesDynamicGroupLastEnabled;

		public PhysicsLinkedListData<TriggerZonesEntityData> Entities;

		public PhysicsLinkedListLinksData EntitiesDynamicGroupLinks;

		public int[] EntitiesDynamicGroupEntitiesIds;

		public bool[] EntitiesDynamicGroupLastEnabled;

		public readonly Dictionary<int, HashSet<int>> ContactsEntityToTriggerZone;

		public readonly Dictionary<int, HashSet<int>> ContactsTriggerZoneToEntity;

		public readonly List<HashSet<int>> HashSetPool;

		public int HashSetPoolItemsCount;

		public readonly List<int> SpatialStructQueriesResult;

		public readonly List<int> Entered;

		public readonly List<int> Exited;
	}
}

using System.Collections.Generic;
using ClientCore.DataModel;
using ClientCore.Replication.ReplicatedEntitiesEventsData;
using Models.Replication.EntitiesParams;
using Models.Utils.Collections.EventsSet;
using Models.Utils.TimeCache;

namespace ClientCore.Replication.CachedDataUpdater
{
	public class CachedDataUpdater : ICachedDataUpdater
	{
		private readonly IReplicatedEntitiesEventsData _replicatedEntitiesEventsData;

		private readonly Dictionary<int, IDataModel> _cachedData;

		private readonly EntitiesParamsModel _entitiesParamsModel;

		private readonly ITimeCache<int> _temporaryEntitiesTimeCache;

		private readonly HashSet<int> _temporaryCachedEntities;

		public CachedDataUpdater(IReplicatedEntitiesEventsData replicatedEntitiesEventsData, Dictionary<int, IDataModel> cachedData, long cacheTime, EntitiesParamsModel entitiesParamsModel)
		{
		}

		public void Update(long now)
		{
		}

		private void ProcessEnteredEvents(IEventsSet<EnteredEntityEventsData> entered)
		{
		}

		private void ProcessLeftEvents(long now, IEventsSet<LeftEntityEventData> left)
		{
		}
	}
}

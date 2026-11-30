using System;
using System.Collections;
using System.Collections.Generic;
using Models.Models.Settlement;
using Models.References;
using Models.References.Location;
using Models.Replication.BattleEntitiesDescriptions;
using Models.Replication.BattleEntityDescription;
using Models.Replication.EntitiesParams;
using Models.Replication.EntityDataBuilder;
using Models.Replication.EntityStreamReader;
using Models.Replication.ReplicationIndexes;

namespace Models.Replication.BattleEntityReadDescription
{
	public class BattleEntityReadDescriptions : IEnumerable<BattleEntityReadDescription>, IEnumerable
	{
		private readonly Dictionary<BattleEntityReplicationDescription, BattleEntityReadDescription> _descriptions;

		public BattleEntityReadDescriptions(IBattleEntitiesReplicationDescriptions replicationDescriptions, LocationDescription location, SettlementModel settlementModel, EntitiesParamsModel entitiesParamsModel, ReplicationIndexesMaps replicationIndexesMaps, BattleModeDescription battleMode)
		{
		}

		private void Add(BattleEntityReplicationDescription replicationDescription, Func<IEntityStreamReader> entityStreamReader, Func<IEntityDataBuilder> entityDataBuilder, EntityCacheType entityCacheType)
		{
		}

		public Dictionary<BattleEntityReplicationDescription, BattleEntityReadDescription>.ValueCollection.Enumerator GetEnumerator()
		{
			return default(Dictionary<BattleEntityReplicationDescription, BattleEntityReadDescription>.ValueCollection.Enumerator);
		}

		IEnumerator<BattleEntityReadDescription> IEnumerable<BattleEntityReadDescription>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}

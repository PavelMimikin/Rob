using System.Collections.Generic;
using Core.Updater;
using Framework.Replication.Clock;
using Framework.Replication.DataObserver;
using Game.Global.Clan.Model;
using Models.Data;

namespace Game.Global.Clan.Updater
{
	public class ClanRequestsModelUpdater : IUpdater
	{
		private readonly ClanModel _clientClanModel;

		private readonly RegionUserClientData _regionUserData;

		private readonly HashSet<int> _indexesToRemove;

		private bool _hasClan;

		private IDataObserver _requestsObserver;

		private readonly ReplicationClock _replicationClock;

		public ClanRequestsModelUpdater(ClanModel clientClanModel, RegionUserClientData regionUserData)
		{
		}

		public void Update()
		{
		}
	}
}

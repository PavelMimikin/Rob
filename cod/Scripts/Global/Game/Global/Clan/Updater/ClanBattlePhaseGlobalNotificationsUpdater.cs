using Content.ContentWrappers;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Models.References.ClanBattle;

namespace Game.Global.Clan.Updater
{
	public class ClanBattlePhaseGlobalNotificationsUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly ClanBattleAuctionPeriodConfig _objectsPeriodConfig;

		private readonly ClanBattleAuctionPeriodConfig _sectorsPeriodConfig;

		private readonly INow _now;

		private readonly NotInstantiateLoadedContent<GlobalScreenContent> _content;

		private int _objPeriodIndex;

		private int _sectorPeriodIndex;

		private long _objClanBattleStartTs;

		private long _sectorClanBattleStartTs;

		private bool _isInited;

		private const long _notificationBufferTime = 5000L;

		private long RegionTsOffset
		{
			get
			{
				return 0L;
			}
		}

		public ClanBattlePhaseGlobalNotificationsUpdater(GlobalModel globalModel, NotInstantiateLoadedContent<GlobalScreenContent> content)
		{
		}

		private void Init()
		{
		}

		public void Update()
		{
		}
	}
}

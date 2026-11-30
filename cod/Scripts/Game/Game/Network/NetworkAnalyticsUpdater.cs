using Core.Updater;
using Game.Global.Analytics;
using GameStates;
using Models.Models.RegionUserBattleRoom;

namespace Game.Network
{
	public class NetworkAnalyticsUpdater : IUpdater
	{
		private readonly RoomConnectionInfo _userConnectionInfo;

		private readonly RoomConnectionInfo _regionUserConnectionInfo;

		private readonly RoomConnectionInfo _battleConnectionInfo;

		private readonly RegionUserBattleRoomModel _battleRoomModel;

		private readonly AnalyticsGlobalModel _analyticsGlobalModel;

		private bool _isUserAuthorized;

		private bool _isRegionUserAuthorized;

		private bool _isBattleAuthorized;

		public NetworkAnalyticsUpdater(RoomConnectionInfo userConnectionInfo, RoomConnectionInfo regionUserConnectionInfo, RoomConnectionInfo battleConnectionInfo, RegionUserBattleRoomModel battleRoomModel, AnalyticsGlobalModel analyticsGlobalModel)
		{
		}

		public void Update()
		{
		}
	}
}

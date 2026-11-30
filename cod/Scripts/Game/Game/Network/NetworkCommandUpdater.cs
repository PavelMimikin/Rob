using Core.Updater;
using Game.Global;
using Game.Global.Models;
using Game.Shared;
using GameStates;
using Models.Models.RegionUserBattleRoom;
using Models.Models.RegionUserRealm;
using Models.Models.UserRegion;
using Models.References;
using Network.Connections;

namespace Game.Network
{
	public class NetworkCommandUpdater : IUpdater
	{
		private readonly IRoomConnections _roomConnections;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly GlobalModel _globalModel;

		private readonly ConnectionState _connectionState;

		private readonly RegionUserModel _regionUserModel;

		private readonly RegionUserBattleRoomModel _regionUserBattleRoomModel;

		private readonly UserRegionModel _userRegionModel;

		private readonly RegionUserRealmModel _regionUserRealmModel;

		public NetworkCommandUpdater(GameModel model, IRoomConnections roomConnections)
		{
		}

		public void Update()
		{
		}

		private void SwitchRegion(RegionClusterDescription region, bool inBattle)
		{
		}

		private void LeaveParty()
		{
		}
	}
}

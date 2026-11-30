using Core.Updater;
using Framework.Core.Now;
using Game.Global;
using Game.Global.Models;
using Game.Global.Party;
using Game.Global.UserInited;
using Game.Shared;
using Game.Shared.Models;
using GameStates;
using Models.Data;
using Models.Models.PrimitiveModel;
using Models.Models.PublicId;
using Models.Models.RegionUserBattleRoom;
using Models.Models.RegionUserBuySettlement;
using Models.Models.RegionUserClan;
using Models.Models.RegionUserRealm;
using Models.Models.RegionUserSettlement;
using Models.Models.UserRegion;
using Network.Connections;

namespace Game.Network
{
	public class NetworkStateUpdater : IUpdater
	{
		private readonly RoomConnectionInfo _userConnectionInfo;

		private readonly RoomConnectionInfo _regionUserConnectionInfo;

		private readonly InitedModel _userInitedModel;

		private readonly InitedModel _regionUserInitedModel;

		private readonly UserRegionModel _userRegionModel;

		private readonly INow _userNow;

		private readonly UserClientData _userData;

		private readonly IRoomConnections _roomConnections;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly GameModel _gameModel;

		private readonly RegionUserModel _regionUserModel;

		private readonly RegionUserRealmModel _realmModel;

		private readonly RegionUserBattleRoomModel _battleRoomModel;

		private readonly PublicIdModel _publicIdModel;

		private readonly PartyModel _partyModel;

		private readonly RegionUserClanModel _clanModel;

		private readonly RegionUserBuySettlementModel _buySettlementModel;

		private readonly INow _regionUserNow;

		private readonly RegionUserSettlementModel _regionUserSettlementModel;

		private readonly LoadingModel _loadingModel;

		private readonly IPrimitiveModel<bool> _userIsRequesting;

		private readonly LoadScreensModel _loadScreensModel;

		public NetworkStateUpdater(GameModel model, UserClientData userData, IRoomConnections roomConnections)
		{
		}

		public void Update()
		{
		}

		private void NeedLoadBattleScreen()
		{
		}

		private bool IsLeavingCurrentBattle()
		{
			return false;
		}

		private void NeedLoadScreen(ILoadScreen screen)
		{
		}

		private void ResolveStartGame(bool inBattle)
		{
		}

		private void InRealmNotInBattle()
		{
		}

		private void InPrisonNotInBattle()
		{
		}

		private void ConnectToRegion()
		{
		}

		private void NotInRegion()
		{
		}

		private void GotoFirstStartGame()
		{
		}

		private void GotoMainMenu()
		{
		}

		private void ChangeCurrentStep(NetworkStep step)
		{
		}
	}
}

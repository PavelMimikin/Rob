using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Reputation;
using Game.Locations;
using Game.Shared;
using Game.Targets;
using Network.Connection;

namespace Game.Battle.Prison
{
	public class PrisonUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public PrisonUpdater(GlobalModel globalModel, BattleModel battleModel, IRoomConnection userRoomConnection, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, NetworkStatusModel networkStatusModel, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, ReputationNewAwardModel reputationNewAwardModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}

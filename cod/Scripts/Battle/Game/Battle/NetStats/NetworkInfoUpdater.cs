using ClientCore.Prediction.BattleInputDataModel;
using Core;
using Core.Updater;
using Game.Global.Settings;
using GameStates;
using Network.Connection;

namespace Game.Battle.NetStats
{
	public class NetworkInfoUpdater : IUpdater
	{
		private readonly NetStatsView _netStatsView;

		private readonly NetGraphView _netGraphView;

		private readonly GameSettingsModel _gameSettingModel;

		private readonly IUpdater _netStatsUpdater;

		private readonly IUpdater _netGraphUpdater;

		public NetworkInfoUpdater(NetStatsView netStatsView, NetGraphView netGraphView, IBattleInputDataModel battleInputModel, BattleModel battleModel, IRoomConnection connection, RoomConnectionInfo battleConnectionInfo, GameSettingsModel gameSettingModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}

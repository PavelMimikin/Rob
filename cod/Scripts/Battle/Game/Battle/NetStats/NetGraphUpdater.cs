using ClientCore.Prediction.BattleInputDataModel;
using ClientCore.Time;
using Core;
using Core.Updater;
using Game.Battle.NetStats.InputsStats;
using GameStates;

namespace Game.Battle.NetStats
{
	public class NetGraphUpdater : IUpdater
	{
		private readonly InputsStatsModel _inputsStatsModel;

		private readonly TimeModel _time;

		private readonly IUpdater _statsGraphUpdater;

		private readonly IUpdater _inputsStatsUpdater;

		private readonly IUpdater _interpolationStatsUpdater;

		private readonly IUpdater _connectionStatsUpdater;

		public NetGraphUpdater(NetGraphView view, BattleModel battleModel, IBattleInputDataModel battleInputDataModel, RoomConnectionInfo battleConnectionInfo, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void ReceiveInputsStats()
		{
		}
	}
}

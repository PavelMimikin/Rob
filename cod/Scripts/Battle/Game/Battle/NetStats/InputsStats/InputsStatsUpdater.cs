using ClientCore.Prediction.BattleInputDataModel;
using ClientCore.Time;
using Core.Updater;

namespace Game.Battle.NetStats.InputsStats
{
	public class InputsStatsUpdater : IUpdater
	{
		private readonly InputsStatsModel _model;

		private readonly IBattleInputDataModel _inputDataModel;

		private readonly TimeModel _time;

		public InputsStatsUpdater(InputsStatsModel model, IBattleInputDataModel inputDataModel, TimeModel time)
		{
		}

		public void Update()
		{
		}
	}
}

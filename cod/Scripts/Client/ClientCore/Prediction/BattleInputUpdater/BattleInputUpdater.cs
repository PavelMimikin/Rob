using ClientCore.Prediction.BattleInputDataModel;
using ClientCore.Time;
using Models.Prediction.BattleInput;

namespace ClientCore.Prediction.BattleInputUpdater
{
	public class BattleInputUpdater : IBattleInputUpdater
	{
		private readonly BattleInputModel _battleInputModel;

		private readonly IBattleInputDataModel _battleInputDataModel;

		private readonly TimeModel _time;

		private bool _hasDelayedInput;

		public BattleInputUpdater(IBattleInputDataModel battleInputDataModel, BattleInputModel battleInputModel, TimeModel time)
		{
		}

		public void Update()
		{
		}
	}
}

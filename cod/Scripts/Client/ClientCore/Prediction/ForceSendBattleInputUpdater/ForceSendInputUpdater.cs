using ClientCore.Time;
using Models.Prediction.BattleInput;

namespace ClientCore.Prediction.ForceSendBattleInputUpdater
{
	public class ForceSendInputUpdater : IForceSendInputUpdater
	{
		private readonly BattleInputModel _battleInputModel;

		private readonly TimeModel _time;

		private long _inputTickIndexToGuaranteedDelivery;

		private bool _needForceSendInput;

		public ForceSendInputUpdater(BattleInputModel battleInputModel, TimeModel time)
		{
		}

		public void Update()
		{
		}
	}
}

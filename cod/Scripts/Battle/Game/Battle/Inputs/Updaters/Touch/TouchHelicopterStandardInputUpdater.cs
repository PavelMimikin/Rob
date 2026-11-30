using Core.Updater;
using Game.Battle.Ui;
using Game.Global.Settings;
using Models.Prediction.BattleInput;

namespace Game.Battle.Inputs.Updaters.Touch
{
	public class TouchHelicopterStandardInputUpdater : IUpdater
	{
		private readonly HelicopterControlView _helicopterControlView;

		private readonly BattleInputModel _battleInputModel;

		private readonly IChangeBufferValue<HelicopterInputSetting> _helicopterInput;

		public TouchHelicopterStandardInputUpdater(HelicopterControlView helicopterControlView, BattleInputModel battleInputModel, IChangeBufferValue<HelicopterInputSetting> helicopterInput)
		{
		}

		public void Update()
		{
		}
	}
}

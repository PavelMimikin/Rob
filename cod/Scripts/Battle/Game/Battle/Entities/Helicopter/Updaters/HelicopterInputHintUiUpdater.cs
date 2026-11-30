using Core.Updater;
using Game.Global.Settings;
using Utils.UiState;

namespace Game.Battle.Entities.Helicopter.Updaters
{
	public class HelicopterInputHintUiUpdater : IUpdater
	{
		private readonly StateElementBase _hintState;

		private readonly IChangeBufferValue<HelicopterInputSetting> _inputSetting;

		public HelicopterInputHintUiUpdater(StateElementBase hintState, IChangeBufferValue<HelicopterInputSetting> inputSetting)
		{
		}

		public void Update()
		{
		}
	}
}

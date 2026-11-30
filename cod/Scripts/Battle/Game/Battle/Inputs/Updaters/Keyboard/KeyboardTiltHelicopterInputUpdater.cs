using Core.Updater;
using Game.Global.Settings;
using Models.Prediction.BattleInput;
using UnityEngine.InputSystem;

namespace Game.Battle.Inputs.Updaters.Keyboard
{
	public class KeyboardTiltHelicopterInputUpdater : IUpdater
	{
		private readonly InputAction _pitchRoll;

		private readonly IChangeBufferValue<HelicopterInputSetting> _inputSetting;

		private readonly BattleInputModel _battleInputModel;

		private readonly HelicopterInputSetting _setting;

		public KeyboardTiltHelicopterInputUpdater(InputAction pitchRoll, HelicopterInputSetting setting, IChangeBufferValue<HelicopterInputSetting> inputSetting, BattleInputModel battleInputModel)
		{
		}

		public void Update()
		{
		}
	}
}

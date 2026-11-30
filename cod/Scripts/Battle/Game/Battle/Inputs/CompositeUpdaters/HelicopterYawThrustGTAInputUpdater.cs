using Core.Updater;
using Game.Global.Settings;
using Models.Prediction.BattleInput;
using UnityEngine.InputSystem;

namespace Game.Battle.Inputs.CompositeUpdaters
{
	public class HelicopterYawThrustGTAInputUpdater : IUpdater
	{
		private readonly BattleInputModel _battleInputModel;

		private readonly IChangeBufferValue<HelicopterInputSetting> _inputSetting;

		private readonly InputAction _thrust;

		private readonly InputAction _yaw;

		public HelicopterYawThrustGTAInputUpdater(BattleInputModel battleInputModel, IChangeBufferValue<HelicopterInputSetting> inputSetting, InputAction thrust, InputAction yaw)
		{
		}

		public void Update()
		{
		}
	}
}

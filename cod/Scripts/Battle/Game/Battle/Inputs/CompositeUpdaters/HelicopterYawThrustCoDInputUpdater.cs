using ClientCore.Time;
using Core.Updater;
using Game.Battle.EntityModel.Helicopter;
using Game.Battle.EntityModel.Player;
using Game.Global.Settings;
using Models.Prediction.BattleInput;
using UnityEngine.InputSystem;

namespace Game.Battle.Inputs.CompositeUpdaters
{
	public class HelicopterYawThrustCoDInputUpdater : IUpdater
	{
		private readonly BattleInputModel _battleInputModel;

		private readonly IChangeBufferValue<HelicopterInputSetting> _inputSetting;

		private readonly InputAction _thrust;

		private readonly InputAction _yaw;

		private readonly PlayerRotationInputModel _playerRotationInput;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly HelicopterViewDescriptions _helicopterViewDescriptions;

		private readonly InputAction _helicopterMouseControl;

		private readonly TimeModel _battleTimeModel;

		public HelicopterYawThrustCoDInputUpdater(BattleInputModel battleInputModel, IChangeBufferValue<HelicopterInputSetting> inputSetting, InputAction thrust, InputAction yaw, PlayerRotationInputModel playerRotationInput, IBattleEntitiesModel battleEntitiesModel, HelicopterViewDescriptions helicopterViewDescriptions, TimeModel battleTimeModel)
		{
		}

		public void Update()
		{
		}
	}
}

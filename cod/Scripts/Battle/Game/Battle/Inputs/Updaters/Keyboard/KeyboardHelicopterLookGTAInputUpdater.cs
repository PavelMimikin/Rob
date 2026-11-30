using Core.Updater;
using Game.Battle.EntityModel.Helicopter;
using Game.Battle.EntityModel.Player;
using Game.Global.Settings;
using Game.Shared.Models;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Battle.Inputs.Updaters.Keyboard
{
	public class KeyboardHelicopterLookGTAInputUpdater : IUpdater
	{
		private readonly PlayerRotationInputModel _playerRotationInput;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly SensitivityModel _sensitivityModel;

		private readonly InputAction _lookAction;

		private readonly InputAction _helicopterRMBGRAAction;

		private readonly IChangeBufferValue<HelicopterInputSetting> _helicopterInput;

		private readonly float _topThreshold;

		private readonly float _bottomThreshold;

		private readonly float _rollThreshold;

		private const float _pitchRollAngleDamp = 6.5f;

		private const float _yawAngleDamp = 1.2f;

		private const float _freeLookTimer = 3f;

		private float _timeLeft;

		private Vector2 _offset;

		public KeyboardHelicopterLookGTAInputUpdater(PlayerRotationInputModel playerRotationInput, IBattleEntitiesModel battleEntitiesModel, SensitivityModel sensitivityModel, InputAction lookAction, InputAction helicopterRmbgraAction, HelicopterViewDescriptions helicopterViewDescriptions, IChangeBufferValue<HelicopterInputSetting> helicopterInput)
		{
		}

		public void Update()
		{
		}

		private void HandleDefaultLook(Vector2 lookInput, float roll)
		{
		}
	}
}

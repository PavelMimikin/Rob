using Core.Updater;
using Game.Battle.EntityModel.Helicopter;
using Game.Battle.EntityModel.Player;
using Game.Global.Settings;
using Game.Shared.Models;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Battle.Inputs.Updaters.Keyboard
{
	public class KeyboardHelicopterLookCoDInputUpdater : IUpdater
	{
		private readonly PlayerRotationInputModel _playerRotationInput;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly SensitivityModel _sensitivityModel;

		private readonly InputAction _lookAction;

		private readonly InputAction _helicopterRmbCoDAction;

		private readonly IChangeBufferValue<HelicopterInputSetting> _helicopterInput;

		private readonly float _topThreshold;

		private readonly float _bottomThreshold;

		private const float _maxDeltaDegree = 160f;

		private Vector2 _direction;

		public KeyboardHelicopterLookCoDInputUpdater(PlayerRotationInputModel playerRotationInput, IBattleEntitiesModel battleEntitiesModel, SensitivityModel sensitivityModel, InputAction lookAction, InputAction helicopterRMBCoDAction, HelicopterViewDescriptions helicopterViewDescriptions, IChangeBufferValue<HelicopterInputSetting> helicopterInput)
		{
		}

		public void Update()
		{
		}

		private bool IsDriver(PlayerEntityModel player)
		{
			return false;
		}
	}
}

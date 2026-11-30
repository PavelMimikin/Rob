using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Ui.Look;
using Game.Global.Settings;
using Game.Shared.Models;
using UnityEngine;

namespace Game.Battle.Inputs.Updaters.Touch
{
	public class TouchHelicopterStandardLookInputUpdater : IUpdater
	{
		private const float _changeSpeed = 0.5f;

		private const float _freeLookTimer = 5f;

		private readonly PlayerRotationInputModel _playerRotationInput;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly float _topThreshold;

		private readonly float _bottomThreshold;

		private readonly SensitivityModel _sensitivityModel;

		private readonly LookView _lookView;

		private readonly IChangeBufferValue<HelicopterInputSetting> _helicopterInput;

		private float _timeLeft;

		public TouchHelicopterStandardLookInputUpdater(PlayerRotationInputModel playerRotationInput, IBattleEntitiesModel battleEntitiesModel, SensitivityModel sensitivityModel, LookView lookView, float upLookPitchThreshold, float downLookPitchThreshold, IChangeBufferValue<HelicopterInputSetting> helicopterInput)
		{
		}

		public void Update()
		{
		}

		private void HandleDefaultLook(Vector2 lookInput)
		{
		}
	}
}

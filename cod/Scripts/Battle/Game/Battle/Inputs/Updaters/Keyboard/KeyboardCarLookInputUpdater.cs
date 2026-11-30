using Cinemachine;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Shared.Models;

namespace Game.Battle.Inputs.Updaters.Keyboard
{
	public class KeyboardCarLookInputUpdater : IUpdater
	{
		private readonly PlayerRotationInputModel _playerRotationInput;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly SensitivityModel _sensitivityModel;

		private readonly InputActions.BattleActions _actions;

		private readonly float _topThreshold;

		private readonly float _bottomThreshold;

		private readonly Cinemachine3rdPersonFollow _cameraFollow;

		public KeyboardCarLookInputUpdater(BattleModel battleModel, SensitivityModel sensitivityModel, InputActions.BattleActions actions, BattleScreenContent battleScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}

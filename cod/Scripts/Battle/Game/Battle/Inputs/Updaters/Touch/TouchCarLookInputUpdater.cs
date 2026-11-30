using Cinemachine;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Ui.Look;
using Game.Shared.Models;

namespace Game.Battle.Inputs.Updaters.Touch
{
	public class TouchCarLookInputUpdater : IUpdater
	{
		private readonly PlayerRotationInputModel _playerRotationInput;

		private readonly float _topThreshold;

		private readonly float _bottomThreshold;

		private readonly SensitivityModel _sensitivityModel;

		private readonly LookView _lookView;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly Cinemachine3rdPersonFollow _cameraFollow;

		public TouchCarLookInputUpdater(BattleModel battleModel, SensitivityModel sensitivityModel, LookView lookView, BattleScreenContent battleScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}

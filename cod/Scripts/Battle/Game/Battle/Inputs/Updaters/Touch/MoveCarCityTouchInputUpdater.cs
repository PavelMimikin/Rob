using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Ui;
using Models.Prediction.BattleInput;

namespace Game.Battle.Inputs.Updaters.Touch
{
	public class MoveCarCityTouchInputUpdater : IUpdater
	{
		private readonly CarControlView _carControlView;

		private readonly BattleInputModel _battleInputModel;

		private readonly PlayerMovementInputModel _movementInputModel;

		public MoveCarCityTouchInputUpdater(CarControlView carControlView, BattleInputModel battleInputModel, PlayerMovementInputModel movementInputModel)
		{
		}

		public void Update()
		{
		}
	}
}

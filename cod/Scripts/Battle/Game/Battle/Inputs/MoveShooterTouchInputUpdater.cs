using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Ui.MoveDpad;
using Models.Prediction.BattleInput;

namespace Game.Battle.Inputs
{
	public class MoveShooterTouchInputUpdater : IUpdater
	{
		private readonly MoveDpadView _moveDpadView;

		private readonly BattleInputModel _battleInputModel;

		private readonly PlayerMovementInputModel _playerMovementInputModel;

		private readonly PlayerRotationInputModel _playerRotationInputModel;

		public MoveShooterTouchInputUpdater(MoveDpadView moveDpadView, BattleInputModel battleInputModel, PlayerMovementInputModel playerMovementInputModel, PlayerRotationInputModel playerRotationInputModel)
		{
		}

		public void Update()
		{
		}
	}
}

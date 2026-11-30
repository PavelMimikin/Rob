using Core.Updater;
using Game.Battle.EntityModel.Player;
using Models.Prediction.BattleInput;
using UnityEngine.InputSystem;

namespace Game.Battle.Inputs.Keyboard
{
	public class MoveShooterKeyboardInputUpdater : IUpdater
	{
		private readonly InputAction _moveAction;

		private readonly BattleInputModel _battleInputModel;

		private readonly PlayerRotationInputModel _playerRotationInputModel;

		private readonly PlayerMovementInputModel _playerMovementInputModel;

		public MoveShooterKeyboardInputUpdater(InputAction moveAction, BattleInputModel battleInputModel, PlayerMovementInputModel playerMovementInputModel, PlayerRotationInputModel playerRotationInputModel)
		{
		}

		public void Update()
		{
		}
	}
}

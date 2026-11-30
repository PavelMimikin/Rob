using Core.Updater;
using Game.Battle.EntityModel.Player;
using Models.Prediction.BattleInput;
using UnityEngine.InputSystem;

namespace Game.Battle.Inputs.Updaters.Keyboard
{
	public class MoveVehicleCityKeyboardInputUpdater : IUpdater
	{
		private readonly InputAction _moveAction;

		private readonly BattleInputModel _battleInputModel;

		private readonly PlayerMovementInputModel _movementInputModel;

		public MoveVehicleCityKeyboardInputUpdater(InputAction moveAction, BattleInputModel battleInputModel, PlayerMovementInputModel movementInputModel)
		{
		}

		public void Update()
		{
		}
	}
}

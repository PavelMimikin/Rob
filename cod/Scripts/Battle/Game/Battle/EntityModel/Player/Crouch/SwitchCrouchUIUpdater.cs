using Core.Updater;
using Utils.UiState;

namespace Game.Battle.EntityModel.Player.Crouch
{
	public class SwitchCrouchUIUpdater : IUpdater
	{
		private enum State
		{
			Standing = 0,
			Crouching = 1
		}

		private readonly StateElementBase _crouchButtonState;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private State _oldState;

		public SwitchCrouchUIUpdater(StateElementBase crouchButtonState, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}

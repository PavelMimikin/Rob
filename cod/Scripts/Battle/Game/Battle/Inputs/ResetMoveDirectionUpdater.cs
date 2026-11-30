using Core.Updater;
using Game.Battle.EntityModel.Player;
using Inputs;

namespace Game.Battle.Inputs
{
	public class ResetMoveDirectionUpdater : IUpdater
	{
		private readonly PlayerMovementInputModel _playerMovementInput;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly InputHandlersManager _inputHandlersManager;

		public ResetMoveDirectionUpdater(PlayerMovementInputModel playerMovementInput, IBattleEntitiesModel battleEntitiesModel, InputHandlersManager inputHandlersManager)
		{
		}

		public void Update()
		{
		}
	}
}

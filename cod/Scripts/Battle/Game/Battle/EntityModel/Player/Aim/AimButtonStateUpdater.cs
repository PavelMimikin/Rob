using Core.Updater;
using Utils.UiState;

namespace Game.Battle.EntityModel.Player.Aim
{
	public class AimButtonStateUpdater : IUpdater
	{
		private readonly StateElementBase _aimButtonState;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private bool _isAiming;

		public AimButtonStateUpdater(StateElementBase aimButtonState, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}

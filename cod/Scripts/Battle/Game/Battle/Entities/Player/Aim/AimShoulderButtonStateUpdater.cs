using Core.Updater;
using Utils.UiState;

namespace Game.Battle.Entities.Player.Aim
{
	public class AimShoulderButtonStateUpdater : IUpdater
	{
		private readonly StateGroup _stateGroup;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private bool? _isLeftShoulder;

		public AimShoulderButtonStateUpdater(StateGroup stateGroup, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}

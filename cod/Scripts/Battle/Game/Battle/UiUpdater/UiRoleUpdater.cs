using Core.Updater;
using Utils.UiState;

namespace Game.Battle.UiUpdater
{
	public class UiRoleUpdater : IUpdater
	{
		private readonly StateElementBase _state;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private PlayerRole _role;

		public UiRoleUpdater(StateElementBase state, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}

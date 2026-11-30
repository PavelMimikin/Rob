using Core.Updater;
using Game.Battle.EntityModel.Player;

namespace Game.Battle.Entities.Player.Updaters
{
	public class PlayerStatusViewUpdater : IUpdater
	{
		private readonly KeyboardMemberPanelView _uiView;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public PlayerStatusViewUpdater(KeyboardMemberPanelView uiView, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}

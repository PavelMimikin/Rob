using Core.Updater;
using Game.Battle.Ui;

namespace Game.Battle.EntityModel.Player.Movement
{
	public class PlayerUiSprintUpdater : IUpdater
	{
		private readonly TouchUiView _view;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private bool _isSprinting;

		public PlayerUiSprintUpdater(TouchUiView view, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}

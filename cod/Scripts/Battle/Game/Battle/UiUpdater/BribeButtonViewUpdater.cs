using Core.Updater;
using Game.Battle.Ui;

namespace Game.Battle.UiUpdater
{
	public class BribeButtonViewUpdater : IUpdater
	{
		private readonly ForceLeavePanelView _uiView;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public BribeButtonViewUpdater(ForceLeavePanelView uiView, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}

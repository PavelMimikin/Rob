using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Ui;
using Game.Global.UI;

namespace Game.Battle.UiUpdater
{
	public class ArrestedPanelViewUpdater : IUpdater
	{
		private readonly GlobalInputHoldModel _holdModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private readonly ForceLeavePanelView _view;

		private bool _isArrestingActive;

		public ArrestedPanelViewUpdater(GlobalInputHoldModel holdModel, IBattleEntitiesModel battleEntitiesModel, INow now, ForceLeavePanelView view)
		{
		}

		public void Update()
		{
		}
	}
}

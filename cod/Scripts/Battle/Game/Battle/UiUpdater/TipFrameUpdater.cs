using Core.Updater;
using Game.Battle.Ui;

namespace Game.Battle.UiUpdater
{
	public class TipFrameUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TipPanelView _tipPanelView;

		private int _wantedPoints;

		private bool _isRobber;

		private bool _isBecomeRobber;

		private bool _isInited;

		public TipFrameUpdater(IBattleEntitiesModel battleEntitiesModel, TipPanelView tipPanelView)
		{
		}

		public void Update()
		{
		}
	}
}

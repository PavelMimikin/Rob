using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Ui;

namespace Game.Battle.UiUpdater
{
	public class SurrenderOrderButtonViewUpdater : IUpdater
	{
		private readonly SurrenderOrderView _uiView;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		public SurrenderOrderButtonViewUpdater(SurrenderOrderView uiView, IBattleEntitiesModel battleEntitiesModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}

using Core.Updater;

namespace Game.Battle.Ui
{
	public class TouchReloadButtonViewUpdater : IUpdater
	{
		private readonly TouchReloadButtonView _touchReloadButtonView;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private bool _isReloading;

		public TouchReloadButtonViewUpdater(TouchReloadButtonView touchReloadButtonView, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}

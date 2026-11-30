using Core.Updater;

namespace Game.Battle.Ui
{
	public class CarSirenViewUpdater : IUpdater
	{
		private readonly ISirenView _carSirenButtonView;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public CarSirenViewUpdater(ISirenView carSirenButtonView, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}

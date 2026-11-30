using Core.Updater;

namespace Game.Battle.Ui.CargoUi
{
	public class CargoUiUpdater : IUpdater
	{
		private const int _noCargoValue = 0;

		private const int _hasCargoValue = 1;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CargoUiView _cargoUiView;

		private bool _hasCargo;

		public CargoUiUpdater(IBattleEntitiesModel battleEntitiesModel, CargoUiView cargoUiView)
		{
		}

		public void Update()
		{
		}
	}
}

using Core.Updater;
using Models.Models.BattleCharacter;
using Models.References.Location;

namespace Game.Battle.CargoExchanger
{
	public class CargoExchangerRewardViewUpdater : IUpdater
	{
		private readonly CargoExchangerDialogModel _dialogModel;

		private readonly CargoExchangerDialogView _dialogView;

		private readonly BattleCharacterModel _playerServerModel;

		private readonly LocationDescription _locationDescription;

		private int _totalRevenue;

		public CargoExchangerRewardViewUpdater(CargoExchangerDialogModel dialogModel, CargoExchangerDialogView dialogView, BattleCharacterModel playerServerModel, LocationDescription locationDescription)
		{
		}

		public void Update()
		{
		}

		private int GetCargoesRawCost()
		{
			return 0;
		}
	}
}

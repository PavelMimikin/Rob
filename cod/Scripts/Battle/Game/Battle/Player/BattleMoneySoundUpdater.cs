using Core.Updater;
using Game.Shared.Models;
using Models.Models.Coins;
using Models.Models.Health;

namespace Game.Battle.Player
{
	public class BattleMoneySoundUpdater : IUpdater
	{
		private readonly CoinsModel _copSalaryModel;

		private readonly CoinsModel _coinsModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly HealthModel _healthModel;

		private readonly CoinsModel _cryptoCoinsModel;

		private int _cryptoCoins;

		private int _coins;

		private int _copSalary;

		public BattleMoneySoundUpdater(CoinsModel coinsModel, GlobalUISoundModel uiSoundModel, HealthModel healthModel, CoinsModel cryptoCoinsModel, CoinsModel copSalaryModel)
		{
		}

		public void Update()
		{
		}
	}
}

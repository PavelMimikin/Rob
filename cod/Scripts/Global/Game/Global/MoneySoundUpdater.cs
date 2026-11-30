using Core.Updater;
using Game.Shared.Models;

namespace Game.Global
{
	public class MoneySoundUpdater : IUpdater
	{
		private readonly ICoinsReadonlyModel _coinsModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly ICoinsReadonlyModel _cryptoCoinsModel;

		private int _cryptoCoins;

		private int _coins;

		public MoneySoundUpdater(ICoinsReadonlyModel coinsModel, GlobalUISoundModel uiSoundModel, ICoinsReadonlyModel cryptoCoinsModel)
		{
		}

		public void Update()
		{
		}
	}
}

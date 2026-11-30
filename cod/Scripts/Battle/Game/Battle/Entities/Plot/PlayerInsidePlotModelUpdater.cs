using Core.Updater;
using Models.Models.BattleCharacter;

namespace Game.Battle.Entities.Plot
{
	public class PlayerInsidePlotModelUpdater : IUpdater
	{
		private readonly PlayerInsidePlotModel _playerInsidePlotModel;

		private readonly BattleCharacterModel _characterModel;

		private readonly BattleModel _battleModel;

		public PlayerInsidePlotModelUpdater(PlayerInsidePlotModel playerInsidePlotModel, BattleCharacterModel characterModel, BattleModel battleModel)
		{
		}

		public void Update()
		{
		}
	}
}

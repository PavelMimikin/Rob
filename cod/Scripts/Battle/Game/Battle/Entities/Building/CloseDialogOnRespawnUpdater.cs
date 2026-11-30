using Core.Updater;
using Game.Shared.Models.Screens;
using Models.Models.BattleCharacter;

namespace Game.Battle.Entities.Building
{
	public class CloseDialogOnRespawnUpdater : IUpdater
	{
		private readonly BattleCharacterModel _characterModel;

		private readonly IScreenModel _screenModel;

		public CloseDialogOnRespawnUpdater(BattleCharacterModel characterModel, IScreenModel screenModel)
		{
		}

		public void Update()
		{
		}
	}
}

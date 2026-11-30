using Core.Updater;
using Game.Shared.Models.Screens;
using Models.Models.BattleCharacter;

namespace Game.Battle.Inventory
{
	public class CloseDialogOnCopRoleChangedUpdater : IUpdater
	{
		private readonly BattleCharacterModel _characterModel;

		private readonly IScreenModel _screenModel;

		public CloseDialogOnCopRoleChangedUpdater(BattleCharacterModel characterModel, IScreenModel screenModel)
		{
		}

		public void Update()
		{
		}
	}
}

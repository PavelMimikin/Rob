using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Models.Models.BattleCharacter;

namespace Game.Battle.Entities.BattleCharacter.Animations
{
	public class CharacterLimbComponentsEnableUpdater : IUpdater
	{
		private readonly BattleCharacterEntityView _entityView;

		private readonly BattleCharacterModel _serverModel;

		private bool? _areLimbsEnabled;

		public CharacterLimbComponentsEnableUpdater(BattleCharacterEntityView entityView, BattleCharacterModel serverModel)
		{
		}

		public void Update()
		{
		}

		private void EnableLimbComponents(bool isLimbIKEnabled)
		{
		}
	}
}

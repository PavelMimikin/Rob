using Core.Updater;
using Framework.Core.Now;
using Models.Models.BattleCharacter;

namespace Game.Battle.EntityModel.BattleCharacter.Crouch
{
	public class CharacterCrouchModelUpdater : IUpdater
	{
		private readonly CharacterCrouchModel _crouch;

		private readonly BattleCharacterModel _character;

		private readonly INow _now;

		public CharacterCrouchModelUpdater(CharacterCrouchModel crouch, BattleCharacterModel character, INow now)
		{
		}

		public void Update()
		{
		}
	}
}

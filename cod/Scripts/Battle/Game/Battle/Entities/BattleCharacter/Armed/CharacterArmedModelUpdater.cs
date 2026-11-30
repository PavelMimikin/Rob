using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using Models.Models.BattleCharacter;

namespace Game.Battle.Entities.BattleCharacter.Armed
{
	public class CharacterArmedModelUpdater : IUpdater
	{
		private readonly BattleCharacterModel _characterModel;

		private readonly CharacterArmedModel _characterArmedModel;

		private float _armed;

		private const float _speed = 8f;

		public CharacterArmedModelUpdater(CharacterClientModel client, BattleCharacterModel characterModel)
		{
		}

		public void Update()
		{
		}
	}
}

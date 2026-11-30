using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using Models.Models.Armed;

namespace Game.Battle.Entities.BattleCharacter.Armed
{
	public class CharacterArmedAnimationUpdater : IUpdater
	{
		private readonly ArmedModel _armedModel;

		private readonly CharacterArmedModel _characterArmedModel;

		private readonly CharacterAnimationView _animationView;

		private bool _isArmed;

		public CharacterArmedAnimationUpdater(ArmedModel armedModel, CharacterArmedModel characterArmedModel, CharacterAnimationView animationView)
		{
		}

		public void Update()
		{
		}
	}
}

using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.BattleCharacter;

namespace Game.Battle.Entities.BattleCharacter.Animations
{
	public class ForceEnterAnimationStateUpdater : IUpdater
	{
		private readonly CharacterAnimationView _view;

		private readonly BattleCharacterModel _character;

		private bool _inKnockedOut;

		private bool _isCrouching;

		public ForceEnterAnimationStateUpdater(CharacterAnimationView view, BattleCharacterModel character)
		{
		}

		public void Update()
		{
		}
	}
}

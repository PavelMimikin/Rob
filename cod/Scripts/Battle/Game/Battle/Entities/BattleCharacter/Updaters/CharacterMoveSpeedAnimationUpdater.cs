using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using Models.References.Character;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterMoveSpeedAnimationUpdater : IUpdater
	{
		private readonly CharacterAnimationView _animationView;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly BattleCharacterConfig _config;

		private readonly BattleCharacterViewDescription _viewDescription;

		private bool _isInKnockout;

		public CharacterMoveSpeedAnimationUpdater(CharacterAnimationView animationView, IBattleCharacterStateModel stateModel, BattleCharacterConfig config, BattleCharacterViewDescription viewDescription)
		{
		}

		public void Update()
		{
		}

		private bool IsKnockOut()
		{
			return false;
		}

		private float CalculateKnockoutSpeedModifier()
		{
			return 0f;
		}
	}
}

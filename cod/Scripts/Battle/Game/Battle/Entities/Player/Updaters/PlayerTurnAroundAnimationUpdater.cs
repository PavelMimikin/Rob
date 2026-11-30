using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.EntityModel.Player;
using Game.Battle.Inputs;
using Models.Models.BattleCharacter;

namespace Game.Battle.Entities.Player.Updaters
{
	public class PlayerTurnAroundAnimationUpdater : IUpdater
	{
		private readonly CharacterRelativeVelocityModel _relativeVelocity;

		private readonly CharacterMovementIntentionDirectionModel _movementIntentionDirection;

		private readonly CharacterAnimationView _characterAnimationView;

		private readonly BattleCharacterModel _character;

		private readonly InputModel _sprintInput;

		private readonly InputIntentionModel _sprintIntention;

		private readonly PlayerMovementInputModel _movementInput;

		private bool _turnHandled;

		private bool _isSprintTurning;

		private float _sprintTurnTime;

		private float _sprintTurnWeight;

		public PlayerTurnAroundAnimationUpdater(CharacterRelativeVelocityModel relativeVelocity, CharacterMovementIntentionDirectionModel movementIntentionDirection, CharacterAnimationView characterAnimationView, BattleCharacterModel character, InputModel sprintInput, InputIntentionModel sprintIntention, PlayerMovementInputModel movementInput)
		{
		}

		public void Update()
		{
		}

		private void UpdateSprintTurn(float dot, float sprintWeight)
		{
		}

		private void ResetSprintTurn()
		{
		}

		private bool CanUseSprintTurn()
		{
			return false;
		}
	}
}

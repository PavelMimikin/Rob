using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Global.Character;

namespace Game.Battle.EntityModel.Player.Movement
{
	public class PlayerMovementIntentionDirectionUpdater : IUpdater
	{
		private readonly PlayerMovementInputModel _movementInput;

		private readonly PlayerRotationInputModel _rotationInput;

		private readonly CharacterRotationModel _characterRotation;

		private readonly CharacterMovementIntentionDirectionModel _movementIntentionDirection;

		public PlayerMovementIntentionDirectionUpdater(PlayerMovementInputModel movementInput, PlayerRotationInputModel rotationInput, CharacterRotationModel characterRotation, CharacterMovementIntentionDirectionModel movementIntentionDirection)
		{
		}

		public void Update()
		{
		}
	}
}

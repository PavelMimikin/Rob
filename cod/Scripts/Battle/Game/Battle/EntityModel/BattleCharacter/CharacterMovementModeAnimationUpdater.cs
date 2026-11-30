using System.Numerics;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Crouch;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Models.Models.Armed;
using Models.Models.PrimitiveModel;
using Models.References.Character;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterMovementModeAnimationUpdater : IUpdater
	{
		private readonly CharacterAnimationView _animationView;

		private readonly CharacterCrouchModel _crouchModel;

		private readonly CharacterRelativeVelocityModel _relativeVelocityModel;

		private readonly BattleCharacterConfig _battleCharacterConfig;

		private readonly IPrimitiveModel<bool> _isSprintingModel;

		private readonly ArmedModel _armedModel;

		private Vector2 _moveMode;

		private float _sprint;

		public CharacterMovementModeAnimationUpdater(CharacterAnimationView animationView, CharacterCrouchModel crouchModel, CharacterRelativeVelocityModel relativeVelocityModel, BattleCharacterConfig battleCharacterConfig, IPrimitiveModel<bool> isSprintingModel, ArmedModel armedModel)
		{
		}

		public void Update()
		{
		}
	}
}

using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Views;
using IK;
using Models.Models.Armed;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Movement
{
	public class CharacterMovementAnimationUpdater : IUpdater
	{
		private const float _threshold = 0.001f;

		private readonly IVelocityAnimationView _animationView;

		private readonly CharacterRelativeVelocityModel _relativeVelocity;

		private readonly BlendArgs _blendArgs;

		private readonly ArmedModel _armedModel;

		private Vector2 _currentVelocity;

		private Vector2 _smoothDampVelocity;

		private float _lastVelocityX;

		private float _lastVelocityY;

		private float _acceleration;

		private bool _isArmed;

		public CharacterMovementAnimationUpdater(CharacterRelativeVelocityModel relativeVelocity, IVelocityAnimationView animationView, BlendArgs blendArgs, ArmedModel armedModel)
		{
		}

		public void Update()
		{
		}
	}
}

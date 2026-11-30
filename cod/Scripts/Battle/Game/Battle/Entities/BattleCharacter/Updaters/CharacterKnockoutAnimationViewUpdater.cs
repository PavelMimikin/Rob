using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Knockout;
using Models.Models.TransformModel;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterKnockoutAnimationViewUpdater : IUpdater
	{
		private readonly CharacterAnimationView _animationView;

		private readonly IBattleCharacterStateModel _state;

		private readonly KnockoutModel _knockoutModel;

		private readonly ITransformModel _transformModel;

		private bool _isInKnockout;

		public CharacterKnockoutAnimationViewUpdater(CharacterAnimationView animationView, IBattleCharacterStateModel state, KnockoutModel knockoutModel, ITransformModel transformModel)
		{
		}

		public void Update()
		{
		}

		private void SetDirection()
		{
		}
	}
}

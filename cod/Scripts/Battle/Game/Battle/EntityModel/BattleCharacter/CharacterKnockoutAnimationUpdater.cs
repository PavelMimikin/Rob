using Core.Updater;
using Models.Models.ArrestTarget;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Knockout;
using Models.Models.TransformModel;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterKnockoutAnimationUpdater : IUpdater
	{
		private readonly CharacterAnimationView _animationView;

		private readonly IBattleCharacterStateModel _state;

		private readonly KnockoutModel _knockoutModel;

		private readonly ITransformModel _transformModel;

		private readonly ArrestTargetModel _arrestTargetModel;

		private bool _isInKnockout;

		public CharacterKnockoutAnimationUpdater(CharacterAnimationView animationView, IBattleCharacterStateModel state, KnockoutModel knockoutModel, ITransformModel transformModel, ArrestTargetModel arrestTargetModel)
		{
		}

		public void Update()
		{
		}
	}
}

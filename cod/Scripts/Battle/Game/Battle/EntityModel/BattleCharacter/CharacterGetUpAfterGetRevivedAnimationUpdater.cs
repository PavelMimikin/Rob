using Core.Updater;
using Framework.Core.Now;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Knockout;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterGetUpAfterGetRevivedAnimationUpdater : IUpdater
	{
		private readonly IBattleCharacterStateModel _stateModel;

		private readonly CharacterAnimationView _view;

		private readonly KnockoutModel _knockoutModel;

		private readonly INow _now;

		private float? _progress;

		public CharacterGetUpAfterGetRevivedAnimationUpdater(IBattleCharacterStateModel stateModel, CharacterAnimationView view, KnockoutModel knockoutModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}

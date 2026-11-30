using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Knockdown;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterKnockdownAnimationUpdater : IUpdater
	{
		private readonly CharacterAnimationView _view;

		private readonly KnockdownModel _knockdownModel;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly INow _now;

		private bool _isKnocked;

		private const float _emptyProgressValue = -1f;

		public CharacterKnockdownAnimationUpdater(CharacterAnimationView view, KnockdownModel knockdownModel, IBattleCharacterStateModel stateModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}

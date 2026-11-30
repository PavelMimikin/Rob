using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.ProlongedInteraction;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterInterruptArrestingAnimationUpdater : IUpdater
	{
		private readonly CharacterAnimationView _animationView;

		private readonly ProlongedInteractionModel _prolongedInteractionModel;

		private readonly INow _now;

		public CharacterInterruptArrestingAnimationUpdater(CharacterAnimationView animationView, ProlongedInteractionModel prolongedInteractionModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}

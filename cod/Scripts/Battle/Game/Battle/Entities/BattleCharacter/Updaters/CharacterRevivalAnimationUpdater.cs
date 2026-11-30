using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.ProlongedInteraction;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterRevivalAnimationUpdater : IUpdater
	{
		private readonly CharacterAnimationView _animationView;

		private readonly ProlongedInteractionModel _prolongedInteractionModel;

		public CharacterRevivalAnimationUpdater(CharacterAnimationView animationView, ProlongedInteractionModel prolongedInteractionModel)
		{
		}

		public void Update()
		{
		}
	}
}

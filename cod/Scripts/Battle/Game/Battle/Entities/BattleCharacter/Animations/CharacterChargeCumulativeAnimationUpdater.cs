using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.ProlongedInteraction;

namespace Game.Battle.Entities.BattleCharacter.Animations
{
	internal class CharacterChargeCumulativeAnimationUpdater : LODUpdater
	{
		private readonly CharacterAnimationView _animationView;

		private readonly ProlongedInteractionModel _prolongedInteractionModel;

		public CharacterChargeCumulativeAnimationUpdater(CharacterAnimationView animationView, ProlongedInteractionModel prolongedInteractionModel)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}

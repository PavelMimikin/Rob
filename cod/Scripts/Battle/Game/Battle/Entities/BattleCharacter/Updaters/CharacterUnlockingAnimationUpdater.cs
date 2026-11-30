using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.BattleCharacter;
using Models.Models.ProlongedInteraction;
using Models.Models.WorldEntities;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterUnlockingAnimationUpdater : LODUpdater
	{
		private readonly CharacterAnimationView _animationView;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly ProlongedInteractionModel _prolongedInteractionModel;

		private bool _isActive;

		public CharacterUnlockingAnimationUpdater(CharacterAnimationView animationView, BattleCharacterModel character, BattleModel battleModel)
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStop()
		{
		}

		private void UpdateByActive(bool isActive)
		{
		}

		private bool IsActive()
		{
			return false;
		}
	}
}

using Framework.Core.Now;
using Models.Models.BattleCharacter;
using Models.Models.ProlongedInteraction;
using Models.Models.WorldEntities;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterProgressLootAnimationUpdater : LODUpdater
	{
		private readonly BattleCharacterModel _characterModel;

		private readonly ProlongedInteractionModel _prolongedInteractionModel;

		private readonly CharacterAnimationView _animationView;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly INow _now;

		private long _endTs;

		private bool _isActive;

		private bool _isBagVisible;

		private bool _isUnlocking;

		private bool _isSearchingTrash;

		public CharacterProgressLootAnimationUpdater(BattleCharacterModel characterModel, ProlongedInteractionModel prolongedInteractionModel, CharacterAnimationView animationView, INow now, IBattleEntitiesModel battleEntitiesModel)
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

		private void StopLootingWithoutBag()
		{
		}

		private void UpdateLootingWithoutBag(bool isActive)
		{
		}

		private void StopLootingWithBag()
		{
		}

		private void UpdateLootingWithBag(bool isActive)
		{
		}

		private bool IsActive()
		{
			return false;
		}

		private long GetTakeTime()
		{
			return 0L;
		}
	}
}

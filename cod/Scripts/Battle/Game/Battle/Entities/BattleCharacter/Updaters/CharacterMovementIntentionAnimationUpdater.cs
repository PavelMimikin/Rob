using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.BecomeRobber;
using Models.Models.PrimitiveModel;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterMovementIntentionAnimationUpdater : IUpdater
	{
		private readonly IPrimitiveModel<bool> _hasMovementIntention;

		private readonly BecomeRobberModel _becomeRobberModel;

		private readonly CharacterAnimationView _characterAnimationView;

		private bool _isInitialized;

		private bool _isActive;

		public CharacterMovementIntentionAnimationUpdater(IPrimitiveModel<bool> hasMovementIntention, BecomeRobberModel becomeRobberModel, CharacterAnimationView characterAnimationView)
		{
		}

		public void Update()
		{
		}
	}
}

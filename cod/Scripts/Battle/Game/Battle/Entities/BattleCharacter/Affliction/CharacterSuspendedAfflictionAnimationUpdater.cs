using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Reloading;

namespace Game.Battle.Entities.BattleCharacter.Affliction
{
	public class CharacterSuspendedAfflictionAnimationUpdater : LODUpdater
	{
		private readonly CharacterAnimationView _animationView;

		private readonly AnimationStateAssistant _assistant;

		private readonly CharacterReloadingModel _reloading;

		public CharacterSuspendedAfflictionAnimationUpdater(CharacterAnimationView animationView, CharacterReloadingModel reloading)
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

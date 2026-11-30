using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.BattleStance;

namespace Game.Battle.Entities.BattleCharacter.MeleeAttack
{
	public class CharacterMeleeAttackAnimationUpdater : LODUpdater
	{
		private const float TransitionTime = 0.25f;

		private readonly CharacterAnimationView _view;

		private readonly CharacterMeleeAttackProgressModel _meleeAttack;

		private readonly BattleStanceModel _battleStance;

		private bool _inBoxingStance;

		private bool _isActive;

		private float _boxingValue;

		private float _targetBoxingValue;

		public CharacterMeleeAttackAnimationUpdater(CharacterAnimationView view, CharacterMeleeAttackProgressModel meleeAttack, BattleStanceModel battleStance)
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

		private void UpdateBoxingStance()
		{
		}

		private void UpdateMeleeAttack()
		{
		}
	}
}

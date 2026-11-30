using Core.Updater;
using Framework.Core.Now;
using Models.Models.BreakeColliderModel;
using Models.Models.MeleeAttack;

namespace Game.Battle.Entities.BattleCharacter.MeleeAttack
{
	public class CharacterMeleeAttackProgressModelUpdater : IUpdater
	{
		private enum AttackTypes
		{
			Jab = 0,
			Cross = 1
		}

		private const float _minProgress = 0f;

		private readonly CharacterMeleeAttackProgressModel _clientMeleeAttack;

		private readonly BreakColliderModel _breakCollider;

		private readonly MeleeAttackModel _meleeAttack;

		private readonly INow _now;

		private readonly int[] _attacksSequence;

		private int _attackIndex;

		private bool _isActive;

		public CharacterMeleeAttackProgressModelUpdater(CharacterMeleeAttackProgressModel clientMeleeAttack, MeleeAttackModel meleeAttack, BreakColliderModel breakCollider, INow now)
		{
		}

		public void Update()
		{
		}
	}
}

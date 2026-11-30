namespace Game.Battle.Entities.BattleCharacter.MeleeAttack
{
	public class CharacterMeleeAttackProgressModel
	{
		public float Progress { get; set; }

		public bool IsActive { get; set; }

		public int Type { get; set; }

		public bool IsBreakCollider { get; set; }
	}
}

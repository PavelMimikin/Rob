namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterAimingModel
	{
		public const float ScopeThreshold = 0.7f;

		public const float StartTransitionNormalizedTime = 0.75f;

		public float Aim { get; set; }

		public float AimDirectionX { get; set; }

		public float AimDirectionY { get; set; }
	}
}

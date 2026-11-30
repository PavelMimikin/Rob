namespace Game.Battle.Entities.BattleCharacter.Shoot
{
	public class CharacterFireModel
	{
		public bool IsFiring { get; set; }

		public bool HasShot { get; set; }

		public int ShotIndex { get; set; }

		public float ShotTime { get; set; }

		public void Reset()
		{
		}
	}
}

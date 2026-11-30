using Game.Battle.Equipment.Weapon;
using IK;

namespace Game.Battle.Entities.BattleCharacter.Shoot
{
	public class BattleCharacterBurstingModel
	{
		public float ShotPeriod { get; set; }

		public ShuffleContainer<AnimationIKClip> ShotClips { get; set; }

		public AnimationIKClip FirstShot { get; set; }

		public bool IsFiring { get; set; }

		public void Clear()
		{
		}
	}
}

using Models.References.Weapon;

namespace Game.Battle.Inputs
{
	public class ShotIntentionModel
	{
		public bool IsSet { get; private set; }

		public WeaponDescription Weapon { get; private set; }

		public bool IsFirstInQueue { get; private set; }

		public void Set(WeaponDescription weapon, bool isFirstInQueue)
		{
		}

		public void Unset()
		{
		}
	}
}

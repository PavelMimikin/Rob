using Models.Models.BattleCharacter;
using Models.References.Helicopter;

namespace Models.Models.HelicopterControlOwner
{
	public class HelicopterControlOwnerModel
	{
		public HelicopterControlOwnerDescription OwnerType { get; private set; }

		public BattleCharacterModel Driver { get; private set; }

		public void SetEmpty()
		{
		}

		public void SetDriver(BattleCharacterModel driver)
		{
		}
	}
}

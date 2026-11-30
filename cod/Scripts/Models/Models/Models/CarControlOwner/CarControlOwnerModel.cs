using Models.Models.BattleCharacter;
using Models.References.Car;

namespace Models.Models.CarControlOwner
{
	public class CarControlOwnerModel
	{
		public CarControlOwnerDescription OwnerType { get; private set; }

		public BattleCharacterModel Driver { get; private set; }

		public void SetEmpty()
		{
		}

		public void SetDriver(BattleCharacterModel driver)
		{
		}

		public void SetParkingSystem()
		{
		}
	}
}

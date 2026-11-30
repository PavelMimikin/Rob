using Models.Models.CarUpgradesHolderModel;

namespace Game.Battle.Entities.Car.Models
{
	public class CarUpgradesHolderOpenModel
	{
		public int EntityId { get; set; }

		public CarUpgradesHolderTypeDescription NeedOpenHolder { get; set; }

		public CarUpgradesHolderTypeDescription NeedCloseHolder { get; set; }

		public void Clear()
		{
		}
	}
}

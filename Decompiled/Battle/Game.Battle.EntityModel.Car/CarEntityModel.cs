using Models.Models.Car;

namespace Game.Battle.EntityModel.Car;

public class CarEntityModel : EntityModel
{
	public CarModel ServerModel { get; }

	public CarClientModel ClientModel { get; }

	public CarEntityModel(int id, CarModel serverModel)
		: base(0)
	{
	}
}

using Models.Models.Cargo;

namespace Game.Battle.EntityModel.Cargo.Model;

public class CargoEntityModel : EntityModel
{
	public CargoModel ServerModel { get; }

	public CargoClientModel ClientModel { get; }

	public CargoEntityModel(int id, CargoModel serverModel)
		: base(0)
	{
	}
}

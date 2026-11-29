using Game.Battle.Entities.VehicleLoot;
using Models.Models.VehicleLootModel;

namespace Game.Battle.EntityModel.VehicleLoot;

public class VehicleLootEntityModel : EntityModel
{
	public readonly VehicleLootModel ServerModel;

	public VehicleLootClientModel ClientModel { get; }

	public VehicleLootEntityModel(int id, VehicleLootModel serverModel)
		: base(0)
	{
	}
}

using Models.Models.FurnitureLoot;

namespace Game.Battle.EntityModel.FurnitureLoot;

public class FurnitureLootEntityModel : EntityModel
{
	public FurnitureLootModel ServerModel { get; }

	public FurnitureLootEntityModel(int id, FurnitureLootModel serverModel)
		: base(0)
	{
	}
}

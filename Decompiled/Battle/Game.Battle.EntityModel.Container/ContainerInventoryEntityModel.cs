using Models.Models.ContainerEntityInventory;

namespace Game.Battle.EntityModel.Container;

public class ContainerInventoryEntityModel : EntityModel
{
	public ContainerEntityInventoryModel ServerModel { get; }

	public ContainerInventoryEntityModel(int id, ContainerEntityInventoryModel serverModel)
		: base(0)
	{
	}
}

using Models.Models.Container;
using Models.References.Building;

namespace Game.Battle.EntityModel.Container;

public class ContainerEntityModel : EntityModel
{
	public ContainerModel ServerModel { get; }

	public ClientContainerModel ClientModel { get; }

	public ContainerEntityModel(int id, ContainerModel serverModel, LocationBuildingDescription building)
		: base(0)
	{
	}
}

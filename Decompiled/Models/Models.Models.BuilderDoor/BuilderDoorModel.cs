using Models.Data;
using Models.Models.BuilderDoorDestroy;
using Models.Models.BuilderDoorInitialize;
using Models.Models.DescriptionModel;
using Models.Models.Door;
using Models.References.Door;

namespace Models.Models.BuilderDoor;

public class BuilderDoorModel
{
	public BuilderDoorInitializeModel Initialize { get; }

	public BuilderDoorDestroyModel Destroy { get; }

	public DescriptionModel<LocationBuilderDoorDescription> DescriptionModel { get; }

	public DoorModel DoorModel { get; }

	public BuilderDoorModel(BuilderDoorData data)
	{
	}
}

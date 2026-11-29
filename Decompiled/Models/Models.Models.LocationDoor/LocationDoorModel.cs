using Models.Data;
using Models.Models.Door;
using Models.Models.LocationDoorDestroy;
using Models.Models.LocationDoorInitialize;
using Models.Models.PrimitiveModel;
using Models.References.Container;
using Models.References.Door;

namespace Models.Models.LocationDoor;

public class LocationDoorModel
{
	public int Id { get; }

	public LocationDoorInitializeModel Initialize { get; }

	public LocationDoorDestroyModel Destroy { get; }

	public IPrimitiveModel<UnlockStateDescription> UnlockState { get; }

	public LocationDoorDescription Description { get; }

	public DoorModel DoorModel { get; }

	public LocationDoorModel(int id, LocationDoorDescription locationDoorDescription, LocationDoorData data)
	{
	}
}

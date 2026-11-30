using Models.Models.LocationDoor;

namespace Game.Battle.EntityModel.Door
{
	public class LocationDoorEntityModel : DoorEntityModel<LocationDoorModel>
	{
		public LocationDoorEntityModel(int id, LocationDoorModel serverModel)
			: base(0, (LocationDoorModel)null)
		{
		}
	}
}

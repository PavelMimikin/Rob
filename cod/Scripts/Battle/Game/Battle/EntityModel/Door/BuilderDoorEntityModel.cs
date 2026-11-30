using Models.Models.BuilderDoor;

namespace Game.Battle.EntityModel.Door
{
	public class BuilderDoorEntityModel : DoorEntityModel<BuilderDoorModel>
	{
		public BuilderDoorEntityModel(int id, BuilderDoorModel serverModel)
			: base(0, (BuilderDoorModel)null)
		{
		}
	}
}

using Framework.Replication.Enum;
using Models.References.KinematicObject;
using Models.References.Location;

namespace Models.Models.TriggerContext
{
	public class LocationTriggerContext : ITriggerContext
	{
		private readonly ReadOnlyEnum<KinematicObjectsControllerEntityDescription> _kinematicObjectsControllers;

		public LocationTriggerContext(LocationDescription location)
		{
		}

		public int GetKinematicObjectsController(int index)
		{
			return 0;
		}
	}
}

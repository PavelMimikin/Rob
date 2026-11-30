using Framework.Replication.Enum;
using Models.References.KinematicObject;

namespace Models.Replication.EntityStreamReader
{
	public class LocationKinematicObjectsControllerEntityStreamReader : LocationEntityStreamReader<KinematicObjectsControllerEntityDescription>
	{
		public LocationKinematicObjectsControllerEntityStreamReader(ReadOnlyEnum<KinematicObjectsControllerEntityDescription> @enum)
			: base((ReadOnlyEnum<KinematicObjectsControllerEntityDescription>)null)
		{
		}

		protected override int GetEntityId(KinematicObjectsControllerEntityDescription description)
		{
			return 0;
		}
	}
}

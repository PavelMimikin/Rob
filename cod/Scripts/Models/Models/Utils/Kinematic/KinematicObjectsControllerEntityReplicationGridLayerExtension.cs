using Models.References.Location;

namespace Models.Utils.Kinematic
{
	public static class KinematicObjectsControllerEntityReplicationGridLayerExtension
	{
		public static bool IsLocationContainsLongRangeKinematicObjectsControllers(LocationDescription locationDescription)
		{
			return false;
		}

		public static bool IsLocationContainsShortRangeKinematicObjectsControllers(LocationDescription locationDescription)
		{
			return false;
		}
	}
}

using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Models.Data.Vehicle;
using Models.References.Location;

namespace Models.Data.Role
{
	public class RobbersRoleData : CompositeData, IRoleData, IData
	{
		[CompilerGenerated]
		private readonly MapVehiclesData _003CMapCopVehicles_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationEventData _003CLocationEvent_003Ek__BackingField;

		public MapVehiclesData MapCopVehicles
		{
			[CompilerGenerated]
			get
			{
				return _003CMapCopVehicles_003Ek__BackingField;
			}
		}

		public LocationEventData LocationEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationEvent_003Ek__BackingField;
			}
		}

		public RobbersRoleData(MapVehiclesData mapCopVehicles, LocationDescription location)
		{
		}
	}
}

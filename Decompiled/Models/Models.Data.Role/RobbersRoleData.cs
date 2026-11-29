using Framework.Replication.Data;
using Models.Data.Vehicle;
using Models.References.Location;

namespace Models.Data.Role;

public class RobbersRoleData : CompositeData, IRoleData, IData
{
	public MapVehiclesData MapCopVehicles { get; }

	public LocationEventData LocationEvent { get; }

	public RobbersRoleData(MapVehiclesData mapCopVehicles, LocationDescription location)
	{
	}
}

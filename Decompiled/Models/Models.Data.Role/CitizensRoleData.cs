using Framework.Replication.Data;
using Models.Data.Vehicle;

namespace Models.Data.Role;

public class CitizensRoleData : CompositeData, IRoleData, IData
{
	public MapVehiclesData MapCopVehicles { get; }

	public CitizensRoleData(MapVehiclesData mapCopVehicles)
	{
	}
}

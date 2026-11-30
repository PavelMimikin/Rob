using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Models.Data.Vehicle;

namespace Models.Data.Role
{
	public class CitizensRoleData : CompositeData, IRoleData, IData
	{
		[CompilerGenerated]
		private readonly MapVehiclesData _003CMapCopVehicles_003Ek__BackingField;

		public MapVehiclesData MapCopVehicles
		{
			[CompilerGenerated]
			get
			{
				return _003CMapCopVehicles_003Ek__BackingField;
			}
		}

		public CitizensRoleData(MapVehiclesData mapCopVehicles)
		{
		}
	}
}

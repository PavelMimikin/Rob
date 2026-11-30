using Models.Models.Realm;
using Models.References.Realm;
using Models.References.SettlementBuilding;

namespace Models.Utils.Extensions
{
	public static class SettlementBuildingDescriptionExtensions
	{
		public static bool TryGetParams(this SettlementBuildingDescription settlementBuilding, RealmVersion realmVersion, out SettlementBuildingParams settlementBuildingParams)
		{
			settlementBuildingParams = null;
			return false;
		}

		public static SettlementBuildingParams GetParams(this SettlementBuildingDescription settlementBuilding, RealmVersion realmVersion)
		{
			return null;
		}
	}
}

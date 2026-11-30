using Models.Models.Realm;
using Models.References;
using Models.References.Realm;

namespace Models.Utils.Extensions
{
	public static class SectorDescriptionExtensions
	{
		public static bool TryGetParams(this SectorDescription sector, RealmVersion realmVersion, out SectorParams sectorParams)
		{
			sectorParams = null;
			return false;
		}

		public static SectorParams GetParams(this SectorDescription sector, RealmVersion realmVersion)
		{
			return null;
		}

		public static bool TryGetEnabledParams(this SectorDescription sector, RealmVersion realmVersion, out SectorParams sectorParams, out TierParams tierParams)
		{
			sectorParams = null;
			tierParams = null;
			return false;
		}

		public static bool TryGetEnabledParams(this SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion, out SectorParams sectorParams, out TierParams tierParams)
		{
			sectorParams = null;
			tierParams = null;
			return false;
		}

		public static bool IsEnabled(this SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion)
		{
			return false;
		}

		public static bool IsEnabled(this SectorDescription sector, RealmVersion realmVersion)
		{
			return false;
		}
	}
}

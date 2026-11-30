using Models.Models.Realm;
using Models.References.Realm;

namespace Models.Utils.Extensions
{
	public static class TraderInventoryDescriptionExtensions
	{
		public static bool CheckItemRequiredTierByPlayerSector(TierDescription requiredTier, SectorDescription playerSector, RealmVersion realmVersion)
		{
			return false;
		}

		public static int GetSettlementTierIndex(TierDescription settlementTier)
		{
			return 0;
		}
	}
}

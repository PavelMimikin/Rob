using Models.Models.OwnedClanConquestItemsModel;
using Models.References.ClanBattle;
using Models.References.Realm;

namespace Models.Utils.Extensions
{
	public static class ClanConquestRewardExtensions
	{
		public static bool ClanHasConquestItemsCashReward(IOwnedClanConquestItemsModel<ClanConquestObjectTypeDescription> ownedObjects, IOwnedClanConquestItemsModel<SectorDescription> ownedSectors)
		{
			return false;
		}
	}
}

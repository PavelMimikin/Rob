using Framework.Replication.EnumItem;
using Models.Models.ClanBattleAppointments;
using Models.Models.ClanBattleBetProcess;
using Models.Models.ClanBattleBets;
using Models.Models.OwnedClanConquestItemsModel;

namespace Models.Utils.Extensions
{
	public static class ClanAuctionExtensions
	{
		public static bool IsClanParticipatingInAuctionOrHasItems<T>(ClanBattleBetsModel<T> bets, ClanBattleAppointmentsModel<T> appointments, IOwnedClanConquestItemsModel<T> ownedItems, ClanBattleBetProcessModel<T> clanModelClanBattleObjectBetProcess) where T : class, IEnumItem
		{
			return false;
		}
	}
}

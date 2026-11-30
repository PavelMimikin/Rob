using System;
using Game.Global.Clan.Model;
using Game.Global.Localization;
using Game.Shared.Models;
using Models.References.ClanBattle;
using UnityEngine.Localization;

namespace Game.Global.Clan.ClanShowdown
{
	public static class ClanShowdownRules
	{
		private const long _changeStartOffsetIndexRequestReserveTime = 3000L;

		private static readonly Type _clanShowdownType;

		public static bool IsClanShowdownIconActive(ClanModel clanModel, GlobalNotificationModel globalNotificationModel, long now)
		{
			return false;
		}

		public static bool TryGetClanShowdownTimeLeftToStart(ClanModel clanModel, long now, out long timeLeft, out ClanBattleCompetitorsTeamsSizeDescription teamSize)
		{
			timeLeft = default(long);
			teamSize = null;
			return false;
		}

		public static TimeSpan GetAppointmentTime(int period, int offset, ClanBattleAuctionPeriodConfig clanBattleAuctionPeriodConfig, long regionTsOffset)
		{
			return default(TimeSpan);
		}

		public static TimeSpan GetNextAppointmentTime(long now, int offset, ClanBattleAuctionPeriodConfig clanBattleAuctionPeriodConfig, long regionTsOffset)
		{
			return default(TimeSpan);
		}

		public static bool CanRequestChangeStartOffsetIndex(long now, ClanBattleAuctionPeriodConfig clanBattleAuctionPeriodConfig, long regionTsOffset)
		{
			return false;
		}

		public static bool CanParticipateInClanBattle(GlobalModel globalModel, ProtectionContext protectionContext, ClanLocalization clanLocalization, PartyLocalization partyLocalization, out LocalizedString message)
		{
			message = null;
			return false;
		}
	}
}

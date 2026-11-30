using Models.Models.ExpiringResource;
using Models.Models.PublicId;
using Models.Models.RegionUserBattleRoom;
using Models.Models.RegionUserBuySettlement;
using Models.Models.RegionUserClan;
using Models.Models.RegionUserRealm;
using Models.Models.RegionUserSettlement;
using Models.Models.Rename;
using Models.Models.UserRegion;
using Models.References;
using Models.References.Realm;

namespace Models.Utils
{
	public static class UserStateRules
	{
		public static bool CanRegister(bool userIsRequesting, UserRegionModel userRegionModel, PublicIdModel publicIdModel)
		{
			return false;
		}

		public static bool CanUnbindPublicId(bool userIsRequesting, UserRegionModel userRegionModel, PublicIdModel publicIdModel)
		{
			return false;
		}

		public static bool CanRename(long now, bool userIsRequesting, UserRegionModel userRegionModel, PublicIdModel publicIdModel, RenameModel renameModel, long renameCooldownEndTs)
		{
			return false;
		}

		public static bool CanFindRegion(bool userIsRequesting, UserRegionModel userRegionModel, PublicIdModel publicIdModel)
		{
			return false;
		}

		public static bool CanConnectToRegion(bool userIsRequesting, UserRegionModel userRegionModel, long connectRegionCooldownEndTs, long now)
		{
			return false;
		}

		public static bool CanLeaveFromRegionByUserRegionModel(bool userIsRequesting, UserRegionModel userRegionModel, long now)
		{
			return false;
		}

		public static bool CanLeaveFromRegionByRegionUserModel(RegionUserRealmModel regionUserRealmModel, bool regionUserIsRequesting, UserBattleStateDescription battleState)
		{
			return false;
		}

		public static bool CanLeaveFromRealm(RegionUserBattleRoomModel battleRoomModel, RegionUserClanModel clanModel, RegionUserRealmModel realmModel, bool regionUserIsRequesting, bool partyModelIsRequesting, bool buySettlementModelIsActive, long now)
		{
			return false;
		}

		public static bool CanFindPrisonRoom(bool isLeavingRegion, RegionUserRealmModel realmModel, bool isInPrison, bool regionUserIsRequesting, RegionUserBattleRoomModel battleRoomModel)
		{
			return false;
		}

		public static bool CanJoinShooterBattle(long now, RegionUserRealmModel realmModel, bool regionUserIsRequesting, RegionUserBattleRoomModel battleRoomModel, bool isInParty, bool regionUserPartyIsRequesting, RegionUserClanModel clanModel, bool changePlotAddressModelIsActive, RegionUserBuySettlementModel buySettlementModel, ExpiringResourceModel joinShooterExpiringResource, UserTargetBattleDescription targetBattleModel)
		{
			return false;
		}

		public static bool CanJoinHubBattle(RegionUserRealmModel realmModel, bool regionUserIsRequesting, RegionUserBattleRoomModel battleRoomModel, bool regionUserPartyIsRequesting, RegionUserClanModel clanModel, bool changePlotAddressModelIsActive, RegionUserBuySettlementModel buySettlementModel, UserTargetBattleDescription targetBattleModel)
		{
			return false;
		}

		public static bool CanJoinSettlementBattle(long now, RegionUserRealmModel realmModel, bool regionUserIsRequesting, RegionUserBattleRoomModel battleRoomModel, bool regionUserPartyIsRequesting, RegionUserClanModel clanModel, bool changePlotAddressModelIsActive, RegionUserBuySettlementModel buySettlementModel, ExpiringResourceModel joinSettlementExpiringResource, UserTargetBattleDescription targetBattleModel, RegionUserSettlementModel settlementModel, SectorDescription sector, SettlementDescription settlement)
		{
			return false;
		}

		public static bool CanFindSectorCenterBattle(RegionUserRealmModel realmModel, bool regionUserIsRequesting, RegionUserBattleRoomModel battleRoomModel, bool regionUserPartyIsRequesting, RegionUserClanModel clanModel, bool changePlotAddressModelIsActive, RegionUserBuySettlementModel buySettlementModel, UserTargetBattleDescription targetBattleModel)
		{
			return false;
		}

		private static bool CanFindBattle(bool regionUserIsRequesting, RegionUserBattleRoomModel battleRoomModel)
		{
			return false;
		}

		public static bool CanPerformNotInBattleActions(RegionUserBattleRoomModel battleRoomModel)
		{
			return false;
		}

		private static bool CanFindBattleInRealm(RegionUserRealmModel realmModel, bool regionUserIsRequesting, RegionUserBattleRoomModel battleRoomModel, bool regionUserPartyIsRequesting, RegionUserClanModel clanModel, bool changePlotAddressModelIsActive, RegionUserBuySettlementModel buySettlementModel)
		{
			return false;
		}

		public static bool CanJoinRealm(bool regionUserIsInRegion, bool isLeavingRegion, RegionUserRealmModel realmModel, bool regionUserIsRequesting, bool isRealmSessionConvertedToYears, RegionUserBattleRoomModel battleRoomModel)
		{
			return false;
		}

		public static bool CanLeaveFromParty(RegionUserRealmModel realmModel, bool regionUserPartyIsRequesting, bool regionUserIsRequesting, RegionUserBattleRoomModel battleRoomModel)
		{
			return false;
		}

		public static bool CanSubscribeRealmInfo(long now, RegionUserRealmModel realmModel, bool isSubscribed, bool regionUserIsRequesting, bool regionUserPartyIsRequesting, bool regionUserClanIsRequesting)
		{
			return false;
		}
	}
}

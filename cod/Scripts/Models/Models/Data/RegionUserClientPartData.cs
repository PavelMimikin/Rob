using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Clan;
using Models.Data.Party;
using Models.References;
using Models.References.Clan;

namespace Models.Data
{
	public class RegionUserClientPartData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CRegionTsOffset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCustomizationVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHasGlobalMapVehicle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RegionUserBattleRoomData _003CBattleRoomData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleConnectionData _003CBattleConnectionData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsRequesting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RegionUserPartyData _003CUserParty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PartyData _003CParty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsRequestingClan_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanData _003CClan_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsClanDataActual_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<ClanInviteSlotDescription, RegionUserClanInviteData> _003CClanInvites_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CAvailableForJoinClansListUpdateTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsClanSearchRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CClanSearchRequestTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CClanSearchRequestAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CGetConquestSectorsCooldownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CSettlementVehicleLootLifetimeEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsMainMenuExit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CSendMessageInChatExpiringResourceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSendMessageInChatExpiringResourceAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CSendMessageInRealmChatExpiringResourceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSendMessageInRealmChatExpiringResourceAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CGetClanInfoExpiringResourceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CGetClanInfoExpiringResourceAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsClanBattleFound_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<PlatformDescription> _003CPlatform_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CSettlementConnectionExpiringResourceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSettlementConnectionExpiringResourceAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CShooterConnectionExpiringResourceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CShooterConnectionExpiringResourceAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CRealmsListExpiringResourceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CRealmsListExpiringResourceAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CSearchRealmByIdExpiringResourceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSearchRealmByIdExpiringResourceAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsRealmInfoSubscribed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CEOSIsRequesting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CEOSSetProductUserIdCooldownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReportsData _003CReports_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CMailboxLastChangeTs_003Ek__BackingField;

		public IPrimitiveData<long> RegionTsOffset
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionTsOffset_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> CustomizationVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomizationVersion_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HasGlobalMapVehicle
		{
			[CompilerGenerated]
			get
			{
				return _003CHasGlobalMapVehicle_003Ek__BackingField;
			}
		}

		public RegionUserBattleRoomData BattleRoomData
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleRoomData_003Ek__BackingField;
			}
		}

		public BattleConnectionData BattleConnectionData
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleConnectionData_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsRequesting
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRequesting_003Ek__BackingField;
			}
		}

		public RegionUserPartyData UserParty
		{
			[CompilerGenerated]
			get
			{
				return _003CUserParty_003Ek__BackingField;
			}
		}

		public PartyData Party
		{
			[CompilerGenerated]
			get
			{
				return _003CParty_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsRequestingClan
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRequestingClan_003Ek__BackingField;
			}
		}

		public ClanData Clan
		{
			[CompilerGenerated]
			get
			{
				return _003CClan_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsClanDataActual
		{
			[CompilerGenerated]
			get
			{
				return _003CIsClanDataActual_003Ek__BackingField;
			}
		}

		public ReferenceMapData<ClanInviteSlotDescription, RegionUserClanInviteData> ClanInvites
		{
			[CompilerGenerated]
			get
			{
				return _003CClanInvites_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> AvailableForJoinClansListUpdateTs
		{
			[CompilerGenerated]
			get
			{
				return _003CAvailableForJoinClansListUpdateTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsClanSearchRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CIsClanSearchRequest_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ClanSearchRequestTs
		{
			[CompilerGenerated]
			get
			{
				return _003CClanSearchRequestTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ClanSearchRequestAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CClanSearchRequestAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> GetConquestSectorsCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CGetConquestSectorsCooldownEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> SettlementVehicleLootLifetimeEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementVehicleLootLifetimeEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsMainMenuExit
		{
			[CompilerGenerated]
			get
			{
				return _003CIsMainMenuExit_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> SendMessageInChatExpiringResourceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSendMessageInChatExpiringResourceTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> SendMessageInChatExpiringResourceAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CSendMessageInChatExpiringResourceAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> SendMessageInRealmChatExpiringResourceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSendMessageInRealmChatExpiringResourceTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> SendMessageInRealmChatExpiringResourceAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CSendMessageInRealmChatExpiringResourceAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> GetClanInfoExpiringResourceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CGetClanInfoExpiringResourceTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> GetClanInfoExpiringResourceAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CGetClanInfoExpiringResourceAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsClanBattleFound
		{
			[CompilerGenerated]
			get
			{
				return _003CIsClanBattleFound_003Ek__BackingField;
			}
		}

		public IPrimitiveData<PlatformDescription> Platform
		{
			[CompilerGenerated]
			get
			{
				return _003CPlatform_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> SettlementConnectionExpiringResourceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementConnectionExpiringResourceTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> SettlementConnectionExpiringResourceAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementConnectionExpiringResourceAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ShooterConnectionExpiringResourceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CShooterConnectionExpiringResourceTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ShooterConnectionExpiringResourceAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CShooterConnectionExpiringResourceAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> RealmsListExpiringResourceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmsListExpiringResourceTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> RealmsListExpiringResourceAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmsListExpiringResourceAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> SearchRealmByIdExpiringResourceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSearchRealmByIdExpiringResourceTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> SearchRealmByIdExpiringResourceAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CSearchRealmByIdExpiringResourceAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsRealmInfoSubscribed
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRealmInfoSubscribed_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> EOSIsRequesting
		{
			[CompilerGenerated]
			get
			{
				return _003CEOSIsRequesting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> EOSSetProductUserIdCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CEOSSetProductUserIdCooldownEndTs_003Ek__BackingField;
			}
		}

		public ReportsData Reports
		{
			[CompilerGenerated]
			get
			{
				return _003CReports_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> MailboxLastChangeTs
		{
			[CompilerGenerated]
			get
			{
				return _003CMailboxLastChangeTs_003Ek__BackingField;
			}
		}
	}
}

using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Data.Set;
using Models.Data.Achievement;
using Models.Data.BattlePass;
using Models.Data.Clan;
using Models.Data.Mail;
using Models.Data.Realm;
using Models.Data.Transaction;
using Models.Data.Vehicle;
using Models.Models.Realm;
using Models.References;
using Models.References.Clan;
using Models.References.Realm;
using Models.References.ShopPack;

namespace Models.Data
{
	public class RegionUserCommonPartData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsInRegion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsLeavingRegion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsJoiningRealm_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CRealmId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<LeaveRealmReasonDescription> _003CLeaveRealmReason_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmNameData _003CRealmName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CRealmStartTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<RealmVersion> _003CRealmVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsInPrison_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCryptoCoins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCoins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CBankAccount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CustomizationData _003CCustomization_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OwnedCharacterSkinsData _003COwnedCharacterSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerVehiclesData _003CVehicles_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PrimitiveData<long> _003CSuicideTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SectorDescription> _003CSelfSector_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SettlementDescription> _003CSelfSettlement_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<PlotSlotDescription> _003CPlotSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<UserTargetBattleDescription> _003CTargetBattle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsCreatingClan_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanJoinTypeDescription> _003CClanJoinType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsLeavingClan_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RegionUserClanData _003CUserClan_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<UserClanRequestSlotDescription, RegionUserClanRequestData> _003CClanRequests_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CMovePlotToAnotherSettlementCooldownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CCreateClanCooldownTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CJoinClanCooldownTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CChangePlotAddressIsActive_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SectorDescription> _003CChangePlotAddressSector_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SettlementDescription> _003CChangePlotAddressSettlement_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CChangePlotAddressSpotIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SectorDescription> _003CBuyingSettlementSector_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SettlementDescription> _003CBuyingSettlement_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CBuyingSettlementName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, OwnedSettlementData> _003COwnedSettlements_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EmotionsData _003CEmotions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WeaponSkinsData _003CWeaponSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TattoosData _003CTattoosData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CImprisonmentYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CClaimedImprisonmentYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CBeforePrisonRealmId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmNameData _003CBeforePrisonRealmName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsRealmSessionConvertedToYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<TutorialStepDescription> _003CTutorialStep_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsDebtPaid_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsDebtImprisonmentYearsBonusUsed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CPlotRaidLockEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CEOSProductUserId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ISetData<ReliableNotificationDescription> _003CReliableNotifications_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<ShopPackDescription> _003CShopPacks_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CVipEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MailboxData _003CMailbox_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AchievementsData _003CAchievements_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UsedTransactionsData _003CUsedTransactions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePassPointsData _003CBattlePassPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePassesData _003CBattlePasses_003Ek__BackingField;

		public IPrimitiveData<bool> IsInRegion
		{
			[CompilerGenerated]
			get
			{
				return _003CIsInRegion_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsLeavingRegion
		{
			[CompilerGenerated]
			get
			{
				return _003CIsLeavingRegion_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsJoiningRealm
		{
			[CompilerGenerated]
			get
			{
				return _003CIsJoiningRealm_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> RealmId
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<LeaveRealmReasonDescription> LeaveRealmReason
		{
			[CompilerGenerated]
			get
			{
				return _003CLeaveRealmReason_003Ek__BackingField;
			}
		}

		public RealmNameData RealmName
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmName_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> RealmStartTs
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmStartTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<RealmVersion> RealmVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmVersion_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsInPrison
		{
			[CompilerGenerated]
			get
			{
				return _003CIsInPrison_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> CryptoCoins
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoins_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> Coins
		{
			[CompilerGenerated]
			get
			{
				return _003CCoins_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> BankAccount
		{
			[CompilerGenerated]
			get
			{
				return _003CBankAccount_003Ek__BackingField;
			}
		}

		public CustomizationData Customization
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomization_003Ek__BackingField;
			}
		}

		public OwnedCharacterSkinsData OwnedCharacterSkins
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedCharacterSkins_003Ek__BackingField;
			}
		}

		public PlayerVehiclesData Vehicles
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicles_003Ek__BackingField;
			}
		}

		public PrimitiveData<long> SuicideTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSuicideTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SectorDescription> SelfSector
		{
			[CompilerGenerated]
			get
			{
				return _003CSelfSector_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SettlementDescription> SelfSettlement
		{
			[CompilerGenerated]
			get
			{
				return _003CSelfSettlement_003Ek__BackingField;
			}
		}

		public IPrimitiveData<PlotSlotDescription> PlotSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotSlot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<UserTargetBattleDescription> TargetBattle
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetBattle_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsCreatingClan
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCreatingClan_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanJoinTypeDescription> ClanJoinType
		{
			[CompilerGenerated]
			get
			{
				return _003CClanJoinType_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsLeavingClan
		{
			[CompilerGenerated]
			get
			{
				return _003CIsLeavingClan_003Ek__BackingField;
			}
		}

		public RegionUserClanData UserClan
		{
			[CompilerGenerated]
			get
			{
				return _003CUserClan_003Ek__BackingField;
			}
		}

		public ReferenceMapData<UserClanRequestSlotDescription, RegionUserClanRequestData> ClanRequests
		{
			[CompilerGenerated]
			get
			{
				return _003CClanRequests_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> MovePlotToAnotherSettlementCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CMovePlotToAnotherSettlementCooldownEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> CreateClanCooldownTs
		{
			[CompilerGenerated]
			get
			{
				return _003CCreateClanCooldownTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> JoinClanCooldownTs
		{
			[CompilerGenerated]
			get
			{
				return _003CJoinClanCooldownTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> ChangePlotAddressIsActive
		{
			[CompilerGenerated]
			get
			{
				return _003CChangePlotAddressIsActive_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SectorDescription> ChangePlotAddressSector
		{
			[CompilerGenerated]
			get
			{
				return _003CChangePlotAddressSector_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SettlementDescription> ChangePlotAddressSettlement
		{
			[CompilerGenerated]
			get
			{
				return _003CChangePlotAddressSettlement_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ChangePlotAddressSpotIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CChangePlotAddressSpotIndex_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SectorDescription> BuyingSettlementSector
		{
			[CompilerGenerated]
			get
			{
				return _003CBuyingSettlementSector_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SettlementDescription> BuyingSettlement
		{
			[CompilerGenerated]
			get
			{
				return _003CBuyingSettlement_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> BuyingSettlementName
		{
			[CompilerGenerated]
			get
			{
				return _003CBuyingSettlementName_003Ek__BackingField;
			}
		}

		public DictionaryData<int, OwnedSettlementData> OwnedSettlements
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedSettlements_003Ek__BackingField;
			}
		}

		public EmotionsData Emotions
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotions_003Ek__BackingField;
			}
		}

		public WeaponSkinsData WeaponSkins
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSkins_003Ek__BackingField;
			}
		}

		public TattoosData TattoosData
		{
			[CompilerGenerated]
			get
			{
				return _003CTattoosData_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ImprisonmentYears
		{
			[CompilerGenerated]
			get
			{
				return _003CImprisonmentYears_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ClaimedImprisonmentYears
		{
			[CompilerGenerated]
			get
			{
				return _003CClaimedImprisonmentYears_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> BeforePrisonRealmId
		{
			[CompilerGenerated]
			get
			{
				return _003CBeforePrisonRealmId_003Ek__BackingField;
			}
		}

		public RealmNameData BeforePrisonRealmName
		{
			[CompilerGenerated]
			get
			{
				return _003CBeforePrisonRealmName_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsRealmSessionConvertedToYears
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRealmSessionConvertedToYears_003Ek__BackingField;
			}
		}

		public IPrimitiveData<TutorialStepDescription> TutorialStep
		{
			[CompilerGenerated]
			get
			{
				return _003CTutorialStep_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsDebtPaid
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDebtPaid_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsDebtImprisonmentYearsBonusUsed
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDebtImprisonmentYearsBonusUsed_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> PlotRaidLockEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotRaidLockEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> EOSProductUserId
		{
			[CompilerGenerated]
			get
			{
				return _003CEOSProductUserId_003Ek__BackingField;
			}
		}

		public ISetData<ReliableNotificationDescription> ReliableNotifications
		{
			[CompilerGenerated]
			get
			{
				return _003CReliableNotifications_003Ek__BackingField;
			}
		}

		public SetData<ShopPackDescription> ShopPacks
		{
			[CompilerGenerated]
			get
			{
				return _003CShopPacks_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> VipEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CVipEndTs_003Ek__BackingField;
			}
		}

		public MailboxData Mailbox
		{
			[CompilerGenerated]
			get
			{
				return _003CMailbox_003Ek__BackingField;
			}
		}

		public AchievementsData Achievements
		{
			[CompilerGenerated]
			get
			{
				return _003CAchievements_003Ek__BackingField;
			}
		}

		public UsedTransactionsData UsedTransactions
		{
			[CompilerGenerated]
			get
			{
				return _003CUsedTransactions_003Ek__BackingField;
			}
		}

		public BattlePassPointsData BattlePassPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePassPoints_003Ek__BackingField;
			}
		}

		public BattlePassesData BattlePasses
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePasses_003Ek__BackingField;
			}
		}
	}
}
